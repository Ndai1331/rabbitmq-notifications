using onecare.NotifyService.WebGateway.Models.Events;
using onecare.NotifyService.WebGateway.Models;
using onecare.NotifyService.WebGateway.Models.BackgroundJobs;
using Microsoft.Extensions.Logging;
using Volo.Abp.EventBus.Distributed;

namespace onecare.NotifyService.WebGateway.Services;

/// <summary>
/// Handles OneCare events and converts them to notifications using ABP Event Inbox
/// </summary>
public class NotificationEventHandler : 
    IDistributedEventHandler<AppointmentCreatedEvent>,
    IDistributedEventHandler<AppointmentCancelledEvent>,
    IDistributedEventHandler<DocumentSignedEvent>,
    IDistributedEventHandler<ProxyAuthorizationGrantedEvent>,
    IDistributedEventHandler<ProxyAuthorizationRevokedEvent>
{
    private readonly IFirebaseNotificationService _notificationService;
    private readonly IUserDeviceService _userDeviceService;
    private readonly IFcmBatchJobService _batchJobService;
    private readonly ILogger<NotificationEventHandler> _logger;

    public NotificationEventHandler(
        IFirebaseNotificationService notificationService,
        IUserDeviceService userDeviceService,
        IFcmBatchJobService batchJobService,
        ILogger<NotificationEventHandler> logger)
    {
        _notificationService = notificationService;
        _userDeviceService = userDeviceService;
        _batchJobService = batchJobService;
        _logger = logger;
    }

    /// <summary>
    /// Handle appointment created event (ABP Event Inbox)
    /// </summary>
    public async Task HandleEventAsync(AppointmentCreatedEvent eventData)
    {
        try
        {
            // Get FCM tokens for the user
            var fcmTokens = await _userDeviceService.GetFcmTokensForUserAsync(eventData.UserId);
            
            if (!fcmTokens.Any())
            {
                _logger.LogWarning("No FCM tokens found for user {UserId}", eventData.UserId);
                return;
            }

            // Create FCM batch job
            var batchJob = new FcmBatchJob
            {
                FcmTokens = fcmTokens,
                Title = "📅 Lịch khám đã được tạo",
                Body = $"Lịch khám với {eventData.DoctorName} tại {eventData.HospitalName} vào {eventData.AppointmentDateTime:dd/MM/yyyy HH:mm} đã được tạo thành công.",
                Data = new Dictionary<string, string>
                {
                    ["appointmentId"] = eventData.AppointmentId,
                    ["doctorName"] = eventData.DoctorName,
                    ["hospitalName"] = eventData.HospitalName,
                    ["appointmentDateTime"] = eventData.AppointmentDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    ["patientName"] = eventData.PatientName,
                    ["eventType"] = eventData.EventType
                },
                AndroidChannelId = "appointments",
                EventType = eventData.EventType,
                OriginalEventData = System.Text.Json.JsonSerializer.Serialize(eventData),
                UserId = eventData.UserId
            };

            // Enqueue background job
            var jobId = await _batchJobService.EnqueueJobAsync(batchJob);
            
            _logger.LogInformation("Appointment created notification job enqueued: {JobId} for user {UserId} with {TokenCount} tokens", 
                jobId, eventData.UserId, fcmTokens.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling appointment created event for user {UserId}", eventData.UserId);
        }
    }

    /// <summary>
    /// Handle appointment cancelled event (ABP Event Inbox)
    /// </summary>
    public async Task HandleEventAsync(AppointmentCancelledEvent eventData)
    {
        try
        {
            if (string.IsNullOrEmpty(eventData.FcmToken))
            {
                _logger.LogWarning("No FCM token provided for user {UserId}", eventData.UserId);
                return;
            }

            var notification = new NotificationRequest
            {
                Tokens = new List<string> { eventData.FcmToken },
                Title = "❌ Lịch khám đã bị hủy",
                Body = $"Lịch khám với {eventData.DoctorName} vào {eventData.AppointmentDateTime:dd/MM/yyyy HH:mm} đã bị hủy.{(string.IsNullOrEmpty(eventData.CancellationReason) ? "" : $" Lý do: {eventData.CancellationReason}")}",
                Data = new Dictionary<string, string>
                {
                    ["appointmentId"] = eventData.AppointmentId,
                    ["doctorName"] = eventData.DoctorName,
                    ["appointmentDateTime"] = eventData.AppointmentDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    ["cancellationReason"] = eventData.CancellationReason ?? "",
                    ["patientName"] = eventData.PatientName,
                    ["eventType"] = eventData.EventType
                },
                AndroidChannelId = "appointments"
            };

            var result = await _notificationService.SendNotificationAsync(notification);
            _logger.LogInformation("Appointment cancelled notification sent. Success: {Success}, Message: {Message}", 
                result.Success, result.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling appointment cancelled event for user {UserId}", eventData.UserId);
        }
    }

    /// <summary>
    /// Handle document signed event (ABP Event Inbox)
    /// </summary>
    public async Task HandleEventAsync(DocumentSignedEvent eventData)
    {
        try
        {
            if (string.IsNullOrEmpty(eventData.FcmToken))
            {
                _logger.LogWarning("No FCM token provided for user {UserId}", eventData.UserId);
                return;
            }

            var notification = new NotificationRequest
            {
                Tokens = new List<string> { eventData.FcmToken },
                Title = "✅ Tài liệu đã được ký số",
                Body = $"Tài liệu '{eventData.DocumentTitle}' ({eventData.DocumentType}) đã được ký số thành công vào {eventData.SignedAt:dd/MM/yyyy HH:mm}.",
                Data = new Dictionary<string, string>
                {
                    ["documentId"] = eventData.DocumentId,
                    ["documentTitle"] = eventData.DocumentTitle,
                    ["documentType"] = eventData.DocumentType,
                    ["signedAt"] = eventData.SignedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    ["ownerName"] = eventData.OwnerName,
                    ["eventType"] = eventData.EventType
                },
                AndroidChannelId = "documents"
            };

            var result = await _notificationService.SendNotificationAsync(notification);
            _logger.LogInformation("Document signed notification sent. Success: {Success}, Message: {Message}", 
                result.Success, result.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling document signed event for user {UserId}", eventData.UserId);
        }
    }

    /// <summary>
    /// Handle proxy authorization granted event (ABP Event Inbox)
    /// </summary>
    public async Task HandleEventAsync(ProxyAuthorizationGrantedEvent eventData)
    {
        try
        {
            if (string.IsNullOrEmpty(eventData.FcmToken))
            {
                _logger.LogWarning("No FCM token provided for user {UserId}", eventData.UserId);
                return;
            }

            var permissionsText = string.Join(", ", eventData.Permissions);
            var expiryText = eventData.ExpiryDate.HasValue ? $" đến {eventData.ExpiryDate.Value:dd/MM/yyyy}" : "";

            var notification = new NotificationRequest
            {
                Tokens = new List<string> { eventData.FcmToken },
                Title = "👥 Ủy quyền đã được cấp",
                Body = $"Bạn đã được {eventData.AuthorizedPersonName} ủy quyền thực hiện: {permissionsText}{expiryText}.",
                Data = new Dictionary<string, string>
                {
                    ["authorizationId"] = eventData.AuthorizationId,
                    ["proxyName"] = eventData.ProxyName,
                    ["authorizedPersonName"] = eventData.AuthorizedPersonName,
                    ["grantedAt"] = eventData.GrantedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    ["permissions"] = string.Join(",", eventData.Permissions),
                    ["expiryDate"] = eventData.ExpiryDate?.ToString("yyyy-MM-ddTHH:mm:ssZ") ?? "",
                    ["eventType"] = eventData.EventType
                },
                AndroidChannelId = "authorization"
            };

            var result = await _notificationService.SendNotificationAsync(notification);
            _logger.LogInformation("Proxy authorization granted notification sent. Success: {Success}, Message: {Message}", 
                result.Success, result.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling proxy authorization granted event for user {UserId}", eventData.UserId);
        }
    }

    /// <summary>
    /// Handle proxy authorization revoked event (ABP Event Inbox)
    /// </summary>
    public async Task HandleEventAsync(ProxyAuthorizationRevokedEvent eventData)
    {
        try
        {
            if (string.IsNullOrEmpty(eventData.FcmToken))
            {
                _logger.LogWarning("No FCM token provided for user {UserId}", eventData.UserId);
                return;
            }

            var notification = new NotificationRequest
            {
                Tokens = new List<string> { eventData.FcmToken },
                Title = "🚫 Ủy quyền đã bị thu hồi",
                Body = $"Ủy quyền từ {eventData.AuthorizedPersonName} đã bị thu hồi vào {eventData.RevokedAt:dd/MM/yyyy HH:mm}.{(string.IsNullOrEmpty(eventData.RevocationReason) ? "" : $" Lý do: {eventData.RevocationReason}")}",
                Data = new Dictionary<string, string>
                {
                    ["authorizationId"] = eventData.AuthorizationId,
                    ["proxyName"] = eventData.ProxyName,
                    ["authorizedPersonName"] = eventData.AuthorizedPersonName,
                    ["revokedAt"] = eventData.RevokedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    ["revocationReason"] = eventData.RevocationReason ?? "",
                    ["eventType"] = eventData.EventType
                },
                AndroidChannelId = "authorization"
            };

            var result = await _notificationService.SendNotificationAsync(notification);
            _logger.LogInformation("Proxy authorization revoked notification sent. Success: {Success}, Message: {Message}", 
                result.Success, result.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling proxy authorization revoked event for user {UserId}", eventData.UserId);
        }
    }
}
