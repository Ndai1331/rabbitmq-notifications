using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace onecare.NotifyService.WebGateway.Data.Entities;

/// <summary>
/// Delivery log entity for tracking notification delivery (DB B)
/// </summary>
[Table("DeliveryLogs")]
public class DeliveryLog
{
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// ABP Event Inbox message ID (references AbpInboxEvents.Id)
    /// </summary>
    public Guid? InboxMessageId { get; set; }

    /// <summary>
    /// User ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// FCM token
    /// </summary>
    [Required]
    [StringLength(500)]
    public string FcmToken { get; set; } = string.Empty;

    /// <summary>
    /// Device ID
    /// </summary>
    [StringLength(100)]
    public string? DeviceId { get; set; }

    /// <summary>
    /// Event type that triggered this notification
    /// </summary>
    [Required]
    [StringLength(100)]
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// Notification title
    /// </summary>
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Notification body
    /// </summary>
    [Required]
    [StringLength(500)]
    public string Body { get; set; } = string.Empty;

    /// <summary>
    /// Additional data (JSON)
    /// </summary>
    public string? Data { get; set; }

    /// <summary>
    /// Delivery status
    /// </summary>
    public DeliveryStatus Status { get; set; } = DeliveryStatus.Pending;

    /// <summary>
    /// FCM response message ID
    /// </summary>
    [StringLength(100)]
    public string? FcmMessageId { get; set; }

    /// <summary>
    /// FCM response status
    /// </summary>
    [StringLength(50)]
    public string? FcmStatus { get; set; }

    /// <summary>
    /// Error message if delivery failed
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Error code from FCM
    /// </summary>
    [StringLength(50)]
    public string? ErrorCode { get; set; }

    /// <summary>
    /// Retry count
    /// </summary>
    public int RetryCount { get; set; } = 0;

    /// <summary>
    /// Maximum retry attempts
    /// </summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>
    /// Delivery attempted timestamp
    /// </summary>
    public DateTime? AttemptedAt { get; set; }

    /// <summary>
    /// Delivery completed timestamp
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Created timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Last updated timestamp
    /// </summary>
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Processing duration in milliseconds
    /// </summary>
    public long? ProcessingDurationMs { get; set; }

    /// <summary>
    /// Background job ID
    /// </summary>
    [StringLength(100)]
    public string? BackgroundJobId { get; set; }

    /// <summary>
    /// Check if delivery can be retried
    /// </summary>
    [NotMapped]
    public bool CanRetry => Status == DeliveryStatus.Failed && RetryCount < MaxRetries;
}

/// <summary>
/// Delivery status
/// </summary>
public enum DeliveryStatus
{
    /// <summary>
    /// Delivery is pending
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Delivery is in progress
    /// </summary>
    InProgress = 1,

    /// <summary>
    /// Delivery was successful
    /// </summary>
    Delivered = 2,

    /// <summary>
    /// Delivery failed
    /// </summary>
    Failed = 3,

    /// <summary>
    /// Delivery was cancelled
    /// </summary>
    Cancelled = 4
}
