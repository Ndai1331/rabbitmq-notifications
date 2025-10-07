using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace onecare.NotifyService.WebGateway.Data.Entities;

/// <summary>
/// Inbox message entity for idempotent processing (DB B)
/// </summary>
[Table("InboxMessages")]
public class InboxMessage
{
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Unique message ID from ABP Outbox
    /// </summary>
    [Required]
    [StringLength(450)]
    public string MessageId { get; set; } = string.Empty;

    /// <summary>
    /// Event type
    /// </summary>
    [Required]
    [StringLength(100)]
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// Original event data
    /// </summary>
    [Required]
    public string EventData { get; set; } = string.Empty;

    /// <summary>
    /// Processing status
    /// </summary>
    public InboxProcessingStatus Status { get; set; } = InboxProcessingStatus.Pending;

    /// <summary>
    /// Processing attempts count
    /// </summary>
    public int ProcessingAttempts { get; set; } = 0;

    /// <summary>
    /// Maximum processing attempts
    /// </summary>
    public int MaxProcessingAttempts { get; set; } = 3;

    /// <summary>
    /// Last error message
    /// </summary>
    public string? LastError { get; set; }

    /// <summary>
    /// Processing started timestamp
    /// </summary>
    public DateTime? ProcessingStartedAt { get; set; }

    /// <summary>
    /// Processing completed timestamp
    /// </summary>
    public DateTime? ProcessingCompletedAt { get; set; }

    /// <summary>
    /// Message received timestamp
    /// </summary>
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Created timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Last updated timestamp
    /// </summary>
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Check if message can be processed
    /// </summary>
    [NotMapped]
    public bool CanProcess => Status == InboxProcessingStatus.Pending && ProcessingAttempts < MaxProcessingAttempts;
}

/// <summary>
/// Inbox processing status
/// </summary>
public enum InboxProcessingStatus
{
    /// <summary>
    /// Message is pending processing
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Message is currently being processed
    /// </summary>
    Processing = 1,

    /// <summary>
    /// Message has been processed successfully
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Message processing failed
    /// </summary>
    Failed = 3
}
