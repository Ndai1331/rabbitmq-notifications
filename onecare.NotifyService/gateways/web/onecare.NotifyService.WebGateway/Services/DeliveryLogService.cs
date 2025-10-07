using onecare.NotifyService.WebGateway.Data;
using onecare.NotifyService.WebGateway.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace onecare.NotifyService.WebGateway.Services;

/// <summary>
/// Delivery log service implementation
/// </summary>
public class DeliveryLogService : IDeliveryLogService
{
    private readonly ILogger<DeliveryLogService> _logger;
    private readonly NotifyServiceDbContext _dbContext;

    public DeliveryLogService(ILogger<DeliveryLogService> logger, NotifyServiceDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    public async Task<Guid> CreateDeliveryLogAsync(DeliveryLog deliveryLog)
    {
        try
        {
            deliveryLog.Id = Guid.NewGuid();
            deliveryLog.CreatedAt = DateTime.UtcNow;
            deliveryLog.LastUpdatedAt = DateTime.UtcNow;

            _dbContext.DeliveryLogs.Add(deliveryLog);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Created delivery log {DeliveryLogId} for user {UserId}", 
                deliveryLog.Id, deliveryLog.UserId);

            return deliveryLog.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating delivery log for user {UserId}", deliveryLog.UserId);
            throw;
        }
    }

    public async Task<bool> UpdateDeliveryStatusAsync(Guid deliveryLogId, DeliveryStatus status, string? fcmMessageId = null, string? errorMessage = null, string? errorCode = null)
    {
        try
        {
            var deliveryLog = await _dbContext.DeliveryLogs
                .FirstOrDefaultAsync(d => d.Id == deliveryLogId);

            if (deliveryLog == null)
            {
                _logger.LogWarning("Delivery log {DeliveryLogId} not found", deliveryLogId);
                return false;
            }

            deliveryLog.Status = status;
            deliveryLog.LastUpdatedAt = DateTime.UtcNow;

            if (status == DeliveryStatus.InProgress)
            {
                deliveryLog.AttemptedAt = DateTime.UtcNow;
            }
            else if (status == DeliveryStatus.Delivered || status == DeliveryStatus.Failed)
            {
                deliveryLog.CompletedAt = DateTime.UtcNow;
            }

            if (!string.IsNullOrEmpty(fcmMessageId))
            {
                deliveryLog.FcmMessageId = fcmMessageId;
            }

            if (!string.IsNullOrEmpty(errorMessage))
            {
                deliveryLog.ErrorMessage = errorMessage;
            }

            if (!string.IsNullOrEmpty(errorCode))
            {
                deliveryLog.ErrorCode = errorCode;
            }

            if (status == DeliveryStatus.Failed)
            {
                deliveryLog.RetryCount++;
            }

            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Updated delivery log {DeliveryLogId} status to {Status}", 
                deliveryLogId, status);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating delivery log {DeliveryLogId} status", deliveryLogId);
            return false;
        }
    }

    public async Task<List<DeliveryLog>> GetDeliveryLogsForUserAsync(string userId, int limit = 50)
    {
        try
        {
            if (!Guid.TryParse(userId, out var userGuid))
            {
                _logger.LogWarning("Invalid user ID format: {UserId}", userId);
                return new List<DeliveryLog>();
            }

            return await _dbContext.DeliveryLogs
                .Where(d => d.UserId == userGuid)
                .OrderByDescending(d => d.CreatedAt)
                .Take(limit)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting delivery logs for user {UserId}", userId);
            return new List<DeliveryLog>();
        }
    }

    public async Task<List<DeliveryLog>> GetDeliveryLogsForInboxMessageAsync(Guid inboxMessageId)
    {
        try
        {
            return await _dbContext.DeliveryLogs
                .Where(d => d.InboxMessageId == inboxMessageId)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting delivery logs for inbox message {InboxMessageId}", inboxMessageId);
            return new List<DeliveryLog>();
        }
    }

    public async Task<List<DeliveryLog>> GetFailedDeliveryLogsForRetryAsync(TimeSpan maxAge, int limit = 100)
    {
        try
        {
            var cutoffTime = DateTime.UtcNow - maxAge;

            return await _dbContext.DeliveryLogs
                .Where(d => d.Status == DeliveryStatus.Failed && 
                           d.CanRetry &&
                           d.CreatedAt > cutoffTime)
                .OrderBy(d => d.CreatedAt)
                .Take(limit)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting failed delivery logs for retry");
            return new List<DeliveryLog>();
        }
    }

    public async Task<DeliveryStatistics> GetDeliveryStatisticsAsync(DateTime fromDate, DateTime toDate)
    {
        try
        {
            var logs = await _dbContext.DeliveryLogs
                .Where(d => d.CreatedAt >= fromDate && d.CreatedAt <= toDate)
                .ToListAsync();

            var statistics = new DeliveryStatistics
            {
                TotalDeliveries = logs.Count,
                SuccessfulDeliveries = logs.Count(d => d.Status == DeliveryStatus.Delivered),
                FailedDeliveries = logs.Count(d => d.Status == DeliveryStatus.Failed),
                PendingDeliveries = logs.Count(d => d.Status == DeliveryStatus.Pending || d.Status == DeliveryStatus.InProgress)
            };

            statistics.SuccessRate = statistics.TotalDeliveries > 0 
                ? (double)statistics.SuccessfulDeliveries / statistics.TotalDeliveries * 100 
                : 0;

            statistics.FailureRate = statistics.TotalDeliveries > 0 
                ? (double)statistics.FailedDeliveries / statistics.TotalDeliveries * 100 
                : 0;

            // Calculate average processing time
            var completedLogs = logs.Where(d => d.ProcessingDurationMs.HasValue).ToList();
            if (completedLogs.Any())
            {
                var avgMs = completedLogs.Average(d => d.ProcessingDurationMs!.Value);
                statistics.AverageProcessingTime = TimeSpan.FromMilliseconds(avgMs);
            }

            // Group by event type
            statistics.DeliveriesByEventType = logs
                .GroupBy(d => d.EventType)
                .ToDictionary(g => g.Key, g => g.Count());

            // Group by status
            statistics.DeliveriesByStatus = logs
                .GroupBy(d => d.Status.ToString())
                .ToDictionary(g => g.Key, g => g.Count());

            return statistics;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting delivery statistics");
            return new DeliveryStatistics();
        }
    }

    public async Task<int> CleanupOldDeliveryLogsAsync(TimeSpan maxAge)
    {
        try
        {
            var cutoffTime = DateTime.UtcNow - maxAge;
            
            var oldLogs = await _dbContext.DeliveryLogs
                .Where(d => d.CreatedAt < cutoffTime)
                .ToListAsync();

            _dbContext.DeliveryLogs.RemoveRange(oldLogs);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Cleaned up {Count} old delivery logs", oldLogs.Count);
            return oldLogs.Count;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cleaning up old delivery logs");
            return 0;
        }
    }
}
