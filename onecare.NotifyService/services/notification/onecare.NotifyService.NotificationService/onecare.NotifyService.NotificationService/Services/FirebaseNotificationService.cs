using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using onecare.NotifyService.WebGateway.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace onecare.NotifyService.WebGateway.Services;

/// <summary>
/// Firebase notification service implementation
/// </summary>
public class FirebaseNotificationService : IFirebaseNotificationService
{
    private readonly ILogger<FirebaseNotificationService> _logger;
    private readonly IConfiguration _configuration;
    private readonly FirebaseMessaging _messaging;

    public FirebaseNotificationService(ILogger<FirebaseNotificationService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
        
        // Initialize Firebase Admin SDK
        if (FirebaseApp.DefaultInstance == null)
        {
            var credentials = GetFirebaseCredentials();
            FirebaseApp.Create(new AppOptions()
            {
                Credential = credentials
            });
        }
        
        _messaging = FirebaseMessaging.DefaultInstance;
    }

    public async Task<NotificationResponse> SendNotificationAsync(NotificationRequest request)
    {
        try
        {
            _logger.LogInformation("Sending notification to {TokenCount} tokens", request.Tokens.Count);

            var message = new MulticastMessage
            {
                Tokens = request.Tokens,
                Notification = new Notification
                {
                    Title = request.Title,
                    Body = request.Body,
                    ImageUrl = request.ImageUrl
                },
                Data = request.Data,
                Android = new AndroidConfig
                {
                    Notification = new AndroidNotification
                    {
                        ChannelId = request.AndroidChannelId ?? "default",
                        Sound = request.Sound
                    }
                },
                Apns = new ApnsConfig
                {
                    Aps = new Aps
                    {
                        Badge = request.Badge,
                        Sound = request.Sound
                    }
                }
            };

            var response = await _messaging.SendMulticastAsync(message);
            
            var result = new NotificationResponse
            {
                Success = response.SuccessCount > 0,
                Message = $"Sent {response.SuccessCount} notifications successfully",
                SuccessCount = response.SuccessCount,
                FailureCount = response.FailureCount,
                ResponseId = Guid.NewGuid().ToString()
            };

            // Handle failed notifications
            if (response.FailureCount > 0)
            {
                result.FailedNotifications = new List<FailedNotification>();
                
                for (int i = 0; i < response.Responses.Count; i++)
                {
                    var resp = response.Responses[i];
                    if (!resp.IsSuccess)
                    {
                        result.FailedNotifications.Add(new FailedNotification
                        {
                            Token = request.Tokens[i],
                            ErrorCode = resp.Exception?.GetType().Name ?? "Unknown",
                            ErrorDescription = resp.Exception?.Message ?? "Unknown error"
                        });
                    }
                }
            }

            _logger.LogInformation("Notification sent successfully. Success: {SuccessCount}, Failed: {FailureCount}", 
                result.SuccessCount, result.FailureCount);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending notification");
            return new NotificationResponse
            {
                Success = false,
                Message = $"Error sending notification: {ex.Message}",
                SuccessCount = 0,
                FailureCount = request.Tokens.Count
            };
        }
    }

    public async Task<bool> SendNotificationAsync(string token, string title, string body, Dictionary<string, string>? data = null)
    {
        try
        {
            var message = new Message
            {
                Token = token,
                Notification = new Notification
                {
                    Title = title,
                    Body = body
                },
                Data = data
            };

            var response = await _messaging.SendAsync(message);
            _logger.LogInformation("Notification sent successfully to token: {Token}", token);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending notification to token: {Token}", token);
            return false;
        }
    }

    private GoogleCredential GetFirebaseCredentials()
    {
        // Try to get credentials from configuration
        var serviceAccountKey = _configuration["Firebase:ServiceAccountKey"];
        
        if (!string.IsNullOrEmpty(serviceAccountKey))
        {
            // If service account key is provided as JSON string
            return GoogleCredential.FromJson(serviceAccountKey);
        }

        // Try to get from file path
        var serviceAccountPath = _configuration["Firebase:ServiceAccountPath"];
        if (!string.IsNullOrEmpty(serviceAccountPath) && File.Exists(serviceAccountPath))
        {
            return GoogleCredential.FromFile(serviceAccountPath);
        }

        // Use default credentials (for development/testing)
        _logger.LogWarning("No Firebase service account credentials found. Using default credentials.");
        return GoogleCredential.GetApplicationDefault();
    }
}
