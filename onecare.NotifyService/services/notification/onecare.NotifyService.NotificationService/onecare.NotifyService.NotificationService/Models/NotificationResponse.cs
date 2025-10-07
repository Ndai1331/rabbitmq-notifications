namespace onecare.NotifyService.WebGateway.Models;

/// <summary>
/// Response model for notification sending result
/// </summary>
public class NotificationResponse
{
    /// <summary>
    /// Indicates if the operation was successful
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Response message
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Number of successful notifications sent
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// Number of failed notifications
    /// </summary>
    public int FailureCount { get; set; }

    /// <summary>
    /// List of failed tokens with error details
    /// </summary>
    public List<FailedNotification>? FailedNotifications { get; set; }

    /// <summary>
    /// Firebase response ID for tracking
    /// </summary>
    public string? ResponseId { get; set; }
}

/// <summary>
/// Details of failed notification
/// </summary>
public class FailedNotification
{
    /// <summary>
    /// The token that failed
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Error code from Firebase
    /// </summary>
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>
    /// Error description
    /// </summary>
    public string ErrorDescription { get; set; } = string.Empty;
}
