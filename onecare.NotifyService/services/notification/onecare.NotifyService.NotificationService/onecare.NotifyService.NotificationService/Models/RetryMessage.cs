namespace onecare.NotifyService.WebGateway.Models;

/// <summary>
/// Message wrapper with retry information
/// </summary>
public class RetryMessage<T>
{
    /// <summary>
    /// Original message data
    /// </summary>
    public T Data { get; set; } = default!;

    /// <summary>
    /// Current retry count
    /// </summary>
    public int RetryCount { get; set; } = 0;

    /// <summary>
    /// Maximum retry attempts
    /// </summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>
    /// Message creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Last retry timestamp
    /// </summary>
    public DateTime? LastRetryAt { get; set; }

    /// <summary>
    /// Error messages from previous attempts
    /// </summary>
    public List<string> ErrorMessages { get; set; } = new();

    /// <summary>
    /// Original queue name
    /// </summary>
    public string OriginalQueueName { get; set; } = string.Empty;

    /// <summary>
    /// Check if message should be retried
    /// </summary>
    public bool ShouldRetry => RetryCount < MaxRetries;

    /// <summary>
    /// Increment retry count
    /// </summary>
    public void IncrementRetry()
    {
        RetryCount++;
        LastRetryAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Add error message
    /// </summary>
    public void AddError(string error)
    {
        ErrorMessages.Add($"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] {error}");
    }

    /// <summary>
    /// Get delay for next retry (exponential backoff)
    /// </summary>
    public TimeSpan GetRetryDelay()
    {
        // Exponential backoff: 1s, 2s, 4s, 8s...
        var delaySeconds = Math.Pow(2, RetryCount);
        return TimeSpan.FromSeconds(Math.Min(delaySeconds, 300)); // Max 5 minutes
    }
}
