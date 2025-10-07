using System.ComponentModel.DataAnnotations;

namespace onecare.NotifyService.WebGateway.Models;

/// <summary>
/// Request model for sending Firebase push notifications
/// </summary>
public class NotificationRequest
{
    /// <summary>
    /// List of FCM tokens to send notification to
    /// </summary>
    [Required]
    public List<string> Tokens { get; set; } = new();

    /// <summary>
    /// Notification title
    /// </summary>
    [Required]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Notification body/message
    /// </summary>
    [Required]
    public string Body { get; set; } = string.Empty;

    /// <summary>
    /// Additional data to send with notification
    /// </summary>
    public Dictionary<string, string>? Data { get; set; }

    /// <summary>
    /// Notification image URL
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Android notification channel ID
    /// </summary>
    public string? AndroidChannelId { get; set; }

    /// <summary>
    /// iOS badge count
    /// </summary>
    public int? Badge { get; set; }

    /// <summary>
    /// Sound file name for notification
    /// </summary>
    public string? Sound { get; set; } = "default";
}
