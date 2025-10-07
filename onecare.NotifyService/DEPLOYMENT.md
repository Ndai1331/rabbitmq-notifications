# 🚀 OneCare Notifications Service - Deployment Guide

## 📋 Overview

OneCare Notifications Service là một microservice xử lý Firebase notifications thông qua ABP Event Inbox pattern và RabbitMQ.

## 🏗️ Architecture

```
[OneCare Core] → [RabbitMQ] → [NotifyService] → [FCM API] → [Mobile Apps]
```

## 📁 Project Structure

```
onecare.NotifyService/
├── gateways/web/onecare.NotifyService.WebGateway/    # Main WebGateway project
├── etc/
│   ├── docker-compose-rabbitmq.yml                   # RabbitMQ server
│   ├── docker-compose-notifications.yml              # Notifications service
│   └── docker-compose-onecare-core.yml               # OneCare Core (reference)
├── build-and-deploy.sh                               # Build & push to Docker Hub
├── run-local.sh                                      # Local development
└── Dockerfile                                        # Root Dockerfile (not used)
```

## 🐳 Docker Images

- **RabbitMQ**: `rabbitmq:3-management`
- **Notifications Service**: `longnguyen1331/onecare-notifications:latest`

## 🚀 Quick Start

### 1. Local Development

```bash
# Start RabbitMQ
./run-local.sh

# Or manually:
docker-compose -f etc/docker-compose-rabbitmq.yml up -d
cd gateways/web/onecare.NotifyService.WebGateway
dotnet run
```

### 2. Production Deployment

```bash
# Build and push to Docker Hub
./build-and-deploy.sh

# Deploy services
docker-compose -f etc/docker-compose-rabbitmq.yml up -d
docker-compose -f etc/docker-compose-notifications.yml up -d
```

## ⚙️ Configuration

### Environment Variables

#### Notifications Service
```yaml
# Database
ConnectionStrings__Default: "Host=103.95.199.25;Port=5432;Database=NotifyService;User ID=postgres;Password=newpassword;"
ConnectionStrings__OneCareCore: "Host=103.95.199.25;Port=5432;Database=postgres;User ID=postgres;Password=newpassword;"

# RabbitMQ
RabbitMQ__HostName: "rabbitmq"
RabbitMQ__Port: "5672"
RabbitMQ__UserName: "guest"
RabbitMQ__Password: "guest"
RabbitMQ__ExchangeName: "onecare"

# Firebase
Firebase__ServiceAccountPath: "/app/firebase/firebase-service-account.json"
```

### Volumes

```yaml
volumes:
  - ./logs:/app/Logs                    # Application logs
  - ./firebase:/app/firebase:ro         # Firebase service account key
  - ./certs:/app/certs:ro              # SSL certificates
```

## 🔧 Setup Instructions

### 1. Database Setup

```sql
-- Create NotifyService database
createdb -h 103.95.199.25 -U postgres NotifyService

-- Run migration script
psql -h 103.95.199.25 -U postgres -d NotifyService -f Migrations/001_CreateNotifyServiceTables.sql
```

### 2. Firebase Configuration

1. Download Firebase service account JSON key
2. Place it in `./firebase/firebase-service-account.json`
3. Update `Firebase__ServiceAccountPath` in docker-compose

### 3. Network Configuration

All services use the same network: `onecare-production-network`

```yaml
networks:
  onecare-network:
    name: onecare-production-network
    driver: bridge
    external: true
```

## 📊 Monitoring & Health Checks

### Health Check Endpoints

- **Notifications Service**: `http://localhost:5008/health-status`
- **RabbitMQ Management**: `http://localhost:15672` (guest/guest)

### Logs

```bash
# View notifications service logs
docker logs -f onecare-notifications-production

# View RabbitMQ logs
docker logs -f onecare-rabbitmq
```

### Container Status

```bash
# Check all OneCare containers
docker ps --filter "name=onecare-"

# Check specific service
docker ps --filter "name=onecare-notifications"
```

## 🔄 Event Flow

1. **OneCare Core** creates appointment → writes to ABP Outbox
2. **ABP Outbox Processor** publishes event → RabbitMQ
3. **NotifyService** receives event via ABP Event Inbox
4. **NotificationEventHandler** processes event:
   - Queries FCM tokens from OneCare Core DB
   - Creates background job
   - Sends FCM notifications
   - Logs delivery results

## 🐛 Troubleshooting

### Common Issues

#### 1. RabbitMQ Connection Failed
```bash
# Check RabbitMQ status
docker ps | grep rabbitmq

# Check RabbitMQ logs
docker logs onecare-rabbitmq

# Restart RabbitMQ
docker-compose -f etc/docker-compose-rabbitmq.yml restart
```

#### 2. Database Connection Failed
```bash
# Check database connectivity
psql -h 103.95.199.25 -U postgres -d NotifyService -c "SELECT 1;"

# Check connection strings in docker-compose
docker exec onecare-notifications-production env | grep ConnectionStrings
```

#### 3. Firebase Authentication Failed
```bash
# Check Firebase key file
ls -la ./firebase/firebase-service-account.json

# Check container can access file
docker exec onecare-notifications-production ls -la /app/firebase/
```

### Debug Mode

Enable debug logging by setting:
```yaml
Logging__LogLevel__onecare.NotifyService: "Debug"
```

## 📈 Performance Tuning

### Resource Limits

```yaml
deploy:
  resources:
    limits:
      memory: 1G
      cpus: '0.5'
    reservations:
      memory: 512M
      cpus: '0.25'
```

### RabbitMQ Tuning

```yaml
environment:
  - RABBITMQ_VM_MEMORY_HIGH_WATERMARK=0.6
  - RABBITMQ_DISK_FREE_LIMIT=2GB
```

## 🔒 Security

### Production Checklist

- [ ] Change default RabbitMQ credentials
- [ ] Use HTTPS for all endpoints
- [ ] Secure Firebase service account key
- [ ] Configure proper firewall rules
- [ ] Enable audit logging
- [ ] Regular security updates

## 📞 Support

For issues and questions:
1. Check logs first
2. Verify configuration
3. Test connectivity
4. Contact development team

---

**Last Updated**: $(date)
**Version**: 1.0.0
