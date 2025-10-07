using onecare.NotifyService.WebGateway.Models;

namespace onecare.NotifyService.WebGateway.Services;

/// <summary>
/// Service interface for sending Firebase push notifications
/// </summary>
public interface IFirebaseNotificationService
{
    /// <summary>
    /// Send notification to multiple tokens
    /// </summary>
    /// <param name="request">Notification request</param>
    /// <returns>Notification response</returns>
    Task<NotificationResponse> SendNotificationAsync(NotificationRequest request);

    /// <summary>
    /// Send notification to a single token
    /// </summary>
    /// <param name="token">FCM token</param>
    /// <param name="title">Notification title</param>
    /// <param name="body">Notification body</param>
    /// <param name="data">Additional data</param>
    /// <returns>Success status</returns>
    Task<bool> SendNotificationAsync(string token, string title, string body, Dictionary<string, string>? data = null);
}
