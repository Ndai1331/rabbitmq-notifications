# 🚀 Hướng dẫn Pub/Sub cho hệ thống OneCare Notification

## 📋 Tổng quan

Hệ thống này sử dụng **ABP Framework với Outbox Pattern** và **RabbitMQ** để thực hiện pub/sub pattern, cho phép hệ thống OneCare chính gửi events một cách reliable và NotifyService sẽ nhận và gửi Firebase notifications.

## 🏗️ Kiến trúc ABP Outbox Pattern

```
[User/Staff] 
    │  (Tạo lịch)
    ▼
[onecare-core (ABP Blazor Server)]
    │ 1. Lưu DB (transaction)
    │ 2. Ghi Outbox (AppointmentCreatedEto)
    ▼
[Outbox Processor của ABP]
    │ 3. Publish sự kiện ra broker
    ▼
[RabbitMQ/Kafka  ⟷  Exchange/Topic]
    │ 4. Fan-out đến consumer group "notify"
    ▼
[onecare-notify-service]
    │ 5. ABP Event Inbox (idempotent processing)
    │ 6. Xác định audience → lấy token từ UserDevices
    │ 7. Enqueue Background Job (chunk 500 token)
    ▼
[Background Job Worker(s)]
    │ 8. Gọi FCM HTTP v1 (OAuth2)  (retry/backoff, drop UNREGISTERED)
    ▼
[Firebase Cloud Messaging]
    │ 9. Push xuống thiết bị
```

## 🔧 Cài đặt

### 1. Khởi động Infrastructure
```bash
# Sử dụng docker-compose từ thư mục etc/docker
cd etc/docker
./up.ps1

# Hoặc chạy từng service riêng lẻ
docker-compose up -d postgresql redis rabbitmq
```

### 2. Cấu hình Database
**DB A (OneCare Core)**: Đã có sẵn AppUserDevices và AbpEventOutbox
**DB B (NotifyService)**: Chạy migration script
```sql
-- Tạo database NotifyService
createdb -h localhost -U postgres NotifyService

-- Chạy migration script (tạo DeliveryLogs table)
psql -h localhost -U postgres -d NotifyService -f Migrations/001_CreateNotifyServiceTables.sql

-- ABP sẽ tự động tạo AbpInboxEvents table khi ứng dụng khởi động
```

### 3. Cấu hình Firebase
1. Tạo Firebase project tại [Firebase Console](https://console.firebase.google.com/)
2. Tạo Service Account và download JSON key
3. Đặt file JSON vào thư mục `gateways/web/onecare.NotifyService.WebGateway/`
4. Cập nhật `appsettings.json`:
```json
{
  "Firebase": {
    "ServiceAccountPath": "your-firebase-key.json"
  }
}
```

### 4. Cấu hình Connection Strings
Cập nhật `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=NotifyService;User ID=postgres;Password=myPassword;",
    "OneCareCore": "Host=103.95.199.25;Port=5432;Database=postgres;User ID=postgres;Password=newpassword;"
  }
}
```

### 5. Chạy NotifyService
```bash
cd gateways/web/onecare.NotifyService.WebGateway
dotnet run
```

## 📡 API Endpoints

### ABP Outbox Integration (Recommended)

Hệ thống OneCare sẽ gửi events qua ABP Outbox Processor. NotifyService sẽ nhận events với idempotent processing:

#### 1. Tạo lịch khám (ABP Outbox)
```http
POST /api/abpoutbox/appointment/created
X-Message-Id: {unique-message-id-from-abp-outbox}
Content-Type: application/json

{
  "userId": "user123",
  "appointmentId": "apt_001",
  "doctorName": "BS. Nguyễn Văn A",
  "appointmentDateTime": "2024-01-15T14:30:00Z",
  "hospitalName": "Bệnh viện ABC",
  "patientName": "Nguyễn Thị B"
}
```

### Test API (For Development Only)

#### 1. Tạo lịch khám (Test)
```http
POST /api/event/appointment/created
Content-Type: application/json

{
  "userId": "user123",
  "fcmToken": "fcm_token_here",
  "appointmentId": "apt_001",
  "doctorName": "BS. Nguyễn Văn A",
  "appointmentDateTime": "2024-01-15T14:30:00Z",
  "hospitalName": "Bệnh viện ABC",
  "patientName": "Nguyễn Thị B"
}
```

#### 2. Hủy lịch khám
```http
POST /api/event/appointment/cancelled
Content-Type: application/json

{
  "userId": "user123",
  "fcmToken": "fcm_token_here",
  "appointmentId": "apt_001",
  "doctorName": "BS. Nguyễn Văn A",
  "appointmentDateTime": "2024-01-15T14:30:00Z",
  "cancellationReason": "Bệnh nhân không thể đến",
  "patientName": "Nguyễn Thị B"
}
```

#### 3. Ký số tài liệu
```http
POST /api/event/document/signed
Content-Type: application/json

{
  "userId": "user123",
  "fcmToken": "fcm_token_here",
  "documentId": "doc_001",
  "documentTitle": "Đơn xin nghỉ phép",
  "documentType": "Đơn từ",
  "signedAt": "2024-01-15T10:00:00Z",
  "ownerName": "Nguyễn Thị B"
}
```

#### 4. Cấp ủy quyền
```http
POST /api/event/proxy/authorization/granted
Content-Type: application/json

{
  "userId": "proxy_user456",
  "fcmToken": "fcm_token_proxy",
  "authorizationId": "auth_001",
  "proxyName": "Nguyễn Văn C",
  "authorizedPersonName": "Nguyễn Thị B",
  "grantedAt": "2024-01-15T09:00:00Z",
  "permissions": ["Đặt lịch khám", "Xem hồ sơ"],
  "expiryDate": "2024-12-31T23:59:59Z"
}
```

#### 5. Thu hồi ủy quyền
```http
POST /api/event/proxy/authorization/revoked
Content-Type: application/json

{
  "userId": "proxy_user456",
  "fcmToken": "fcm_token_proxy",
  "authorizationId": "auth_001",
  "proxyName": "Nguyễn Văn C",
  "authorizedPersonName": "Nguyễn Thị B",
  "revokedAt": "2024-01-15T16:00:00Z",
  "revocationReason": "Không cần thiết nữa"
}
```

### Gửi Notification trực tiếp (không qua events)

```http
POST /api/notification/send
Content-Type: application/json

{
  "tokens": ["fcm_token_1", "fcm_token_2"],
  "title": "Thông báo",
  "body": "Nội dung thông báo",
  "data": {
    "key1": "value1",
    "key2": "value2"
  },
  "androidChannelId": "general"
}
```

## 🔄 Cách thức hoạt động

### 1. ABP Outbox Pattern
- **OneCare Core**: Lưu business data + ghi Outbox event trong cùng transaction
- **ABP Outbox Processor**: Đọc Outbox và publish events ra RabbitMQ
- **Reliable**: Đảm bảo event được publish ít nhất 1 lần

### 2. ABP Event Inbox (Idempotent)
- **ABP Event Inbox** tự động handle idempotent processing
- **Built-in deduplication**: ABP framework tự động tránh xử lý trùng lặp events
- **Standard tables**: AbpInboxEvents table được tạo tự động

### 3. User Device Resolution
- **UserDevice Service** lấy FCM tokens từ database
- **Multi-device support**: Một user có thể có nhiều devices
- **Token validation**: Loại bỏ invalid tokens

### 4. Background Job Processing
- **Batch Jobs**: Chia FCM tokens thành chunks (500 tokens/job)
- **Async Processing**: Không block main thread
- **Retry Logic**: Tự động retry khi FCM API fail

### 5. FCM Delivery
- **Firebase Admin SDK**: Gửi notifications qua FCM HTTP v1 API
- **OAuth2 Authentication**: Secure authentication với Firebase
- **Error Handling**: Drop UNREGISTERED tokens, retry others

## 🎯 Queue Names

| Event Type | Queue Name |
|------------|------------|
| Appointment Created | `onecare.appointments.created` |
| Appointment Cancelled | `onecare.appointments.cancelled` |
| Document Signed | `onecare.documents.signed` |
| Proxy Authorization Granted | `onecare.proxy.authorization.granted` |
| Proxy Authorization Revoked | `onecare.proxy.authorization.revoked` |

## 🔄 Retry Mechanism & Dead Letter Queue

### Retry Strategy
- **Max Retries**: 3 lần
- **Retry Strategy**: Exponential Backoff
- **Retry Delays**: 1s → 2s → 4s → DLQ
- **Max Delay**: 5 phút

### Dead Letter Queue (DLQ)
- Messages thất bại sau 3 lần retry sẽ được chuyển vào DLQ
- DLQ naming: `{original_queue_name}.dlq`
- Có thể monitor qua RabbitMQ Management UI

### Queue Structure
```
Main Queue → Retry Queue → Main Queue (with delay) → DLQ (if failed)
```

## 🔍 Monitoring

### Health Checks
- ABP Outbox Integration: `GET /api/abpoutbox/health`
- Delivery Log Service: `GET /api/deliverylog/health`
- Event Service: `GET /api/event/health`
- Notification Service: `GET /api/notification/health`
- Dead Letter Queue: `GET /api/deadletterqueue/health`
- Gateway Health: `GET /health-status`

### Delivery Log Monitoring
- User Delivery Logs: `GET /api/deliverylog/user/{userId}`
- Inbox Delivery Logs: `GET /api/deliverylog/inbox/{inboxMessageId}`
- Failed Deliveries: `GET /api/deliverylog/failed`
- Statistics: `GET /api/deliverylog/statistics?fromDate=2024-01-01&toDate=2024-01-31`
- Last 24h Stats: `GET /api/deliverylog/statistics/last24h`
- Cleanup: `POST /api/deliverylog/cleanup?maxAgeDays=30`

### Dead Letter Queue Monitoring
- Info: `GET /api/deadletterqueue/info`
- Retry Config: `GET /api/deadletterqueue/retry-config`
- RabbitMQ Management UI: `http://localhost:15672`

### Logs
- Tất cả events, retries và notifications được log với Serilog
- Retry attempts được log với level Warning
- DLQ messages được log với level Error
- Có thể xem logs qua Elasticsearch/Kibana

## 🛠️ Troubleshooting

### RabbitMQ không kết nối được
1. Kiểm tra RabbitMQ đã chạy: `docker ps | grep rabbitmq`
2. Kiểm tra port 5672: `telnet localhost 5672`
3. Kiểm tra cấu hình trong `appsettings.json`

### Firebase notification không gửi được
1. Kiểm tra Firebase service account key
2. Kiểm tra FCM token có hợp lệ không
3. Kiểm tra logs để xem lỗi cụ thể

### Events không được xử lý
1. Kiểm tra RabbitMQ connection
2. Kiểm tra queue có messages không
3. Kiểm tra consumer đã start chưa

### Messages bị stuck trong retry queue
1. Kiểm tra retry queue có messages không: RabbitMQ Management UI
2. Kiểm tra TTL settings cho retry queue
3. Kiểm tra logs để xem lỗi cụ thể

### Messages trong Dead Letter Queue
1. Kiểm tra DLQ contents: `GET /api/deadletterqueue/info`
2. Xem RabbitMQ Management UI để inspect messages
3. Kiểm tra logs để xem lỗi gốc
4. Có thể manually reprocess messages từ DLQ

## 📱 Testing

Sử dụng Swagger UI tại `http://localhost:44354/swagger` để test các API endpoints.

## 🔐 Security

Hiện tại hệ thống chưa có authentication. Để production, nên thêm:
- API Key authentication
- JWT tokens
- Rate limiting
- IP whitelisting
