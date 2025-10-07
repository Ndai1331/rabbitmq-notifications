using onecare.NotifyService.WebGateway.Data.Entities;

namespace onecare.NotifyService.WebGateway.Services;

/// <summary>
/// Delivery log service interface
/// </summary>
public interface IDeliveryLogService
{
    /// <summary>
    /// Create delivery log entry
    /// </summary>
    Task<Guid> CreateDeliveryLogAsync(DeliveryLog deliveryLog);

    /// <summary>
    /// Update delivery log status
    /// </summary>
    Task<bool> UpdateDeliveryStatusAsync(Guid deliveryLogId, DeliveryStatus status, string? fcmMessageId = null, string? errorMessage = null, string? errorCode = null);

    /// <summary>
    /// Get delivery logs for a user
    /// </summary>
    Task<List<DeliveryLog>> GetDeliveryLogsForUserAsync(string userId, int limit = 50);

    /// <summary>
    /// Get delivery logs for an inbox message
    /// </summary>
    Task<List<DeliveryLog>> GetDeliveryLogsForInboxMessageAsync(Guid inboxMessageId);

    /// <summary>
    /// Get failed delivery logs for retry
    /// </summary>
    Task<List<DeliveryLog>> GetFailedDeliveryLogsForRetryAsync(TimeSpan maxAge, int limit = 100);

    /// <summary>
    /// Get delivery statistics
    /// </summary>
    Task<DeliveryStatistics> GetDeliveryStatisticsAsync(DateTime fromDate, DateTime toDate);

    /// <summary>
    /// Clean up old delivery logs
    /// </summary>
    Task<int> CleanupOldDeliveryLogsAsync(TimeSpan maxAge);
}

/// <summary>
/// Delivery statistics
/// </summary>
public class DeliveryStatistics
{
    public int TotalDeliveries { get; set; }
    public int SuccessfulDeliveries { get; set; }
    public int FailedDeliveries { get; set; }
    public int PendingDeliveries { get; set; }
    public double SuccessRate { get; set; }
    public double FailureRate { get; set; }
    public TimeSpan AverageProcessingTime { get; set; }
    public Dictionary<string, int> DeliveriesByEventType { get; set; } = new();
    public Dictionary<string, int> DeliveriesByStatus { get; set; } = new();
}
