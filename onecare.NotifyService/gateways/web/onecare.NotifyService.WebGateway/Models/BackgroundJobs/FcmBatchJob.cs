namespace onecare.NotifyService.WebGateway.Models.BackgroundJobs;

/// <summary>
/// Background job for processing FCM notification batches
/// </summary>
public class FcmBatchJob
{
    /// <summary>
    /// Job ID
    /// </summary>
    public string JobId { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// FCM tokens to send notifications to
    /// </summary>
    public List<string> FcmTokens { get; set; } = new();

    /// <summary>
    /// Notification title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Notification body
    /// </summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>
    /// Additional data
    /// </summary>
    public Dictionary<string, string>? Data { get; set; }

    /// <summary>
    /// Android channel ID
    /// </summary>
    public string? AndroidChannelId { get; set; }

    /// <summary>
    /// iOS badge count
    /// </summary>
    public int? Badge { get; set; }

    /// <summary>
    /// Sound file name
    /// </summary>
    public string? Sound { get; set; } = "default";

    /// <summary>
    /// Image URL
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Event type that triggered this notification
    /// </summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// Original event data for reference
    /// </summary>
    public string? OriginalEventData { get; set; }

    /// <summary>
    /// Inbox message ID
    /// </summary>
    public Guid? InboxMessageId { get; set; }

    /// <summary>
    /// User ID
    /// </summary>
    public string? UserId { get; set; }

    /// <summary>
    /// Job priority (higher number = higher priority)
    /// </summary>
    public int Priority { get; set; } = 1;

    /// <summary>
    /// Job creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Job processing attempts
    /// </summary>
    public int ProcessingAttempts { get; set; } = 0;

    /// <summary>
    /// Maximum processing attempts
    /// </summary>
    public int MaxProcessingAttempts { get; set; } = 3;

    /// <summary>
    /// Job processing status
    /// </summary>
    public FcmJobStatus Status { get; set; } = FcmJobStatus.Pending;

    /// <summary>
    /// Processing results
    /// </summary>
    public FcmJobResult? Result { get; set; }

    /// <summary>
    /// Check if job can be processed
    /// </summary>
    public bool CanProcess => Status == FcmJobStatus.Pending && ProcessingAttempts < MaxProcessingAttempts;
}

/// <summary>
/// FCM job processing status
/// </summary>
public enum FcmJobStatus
{
    /// <summary>
    /// Job is pending processing
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Job is currently being processed
    /// </summary>
    Processing = 1,

    /// <summary>
    /// Job has been completed successfully
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Job processing failed
    /// </summary>
    Failed = 3
}

/// <summary>
/// FCM job processing result
/// </summary>
public class FcmJobResult
{
    /// <summary>
    /// Total tokens processed
    /// </summary>
    public int TotalTokens { get; set; }

    /// <summary>
    /// Successful notifications sent
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// Failed notifications
    /// </summary>
    public int FailureCount { get; set; }

    /// <summary>
    /// List of failed tokens
    /// </summary>
    public List<FailedToken> FailedTokens { get; set; } = new();

    /// <summary>
    /// Processing duration
    /// </summary>
    public TimeSpan ProcessingDuration { get; set; }

    /// <summary>
    /// Processing completed timestamp
    /// </summary>
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Error message if job failed
    /// </summary>
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Failed token information
/// </summary>
public class FailedToken
{
    /// <summary>
    /// FCM token that failed
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Error code from FCM
    /// </summary>
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>
    /// Error description
    /// </summary>
    public string ErrorDescription { get; set; } = string.Empty;

    /// <summary>
    /// Should this token be removed from future notifications
    /// </summary>
    public bool ShouldRemove { get; set; }
}
