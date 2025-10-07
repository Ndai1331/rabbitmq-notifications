using Microsoft.AspNetCore.Mvc;
using onecare.NotifyService.WebGateway.Services;
using onecare.NotifyService.WebGateway.Data.Entities;
using Volo.Abp.AspNetCore.Mvc;

namespace onecare.NotifyService.WebGateway.Controllers;

/// <summary>
/// Controller for monitoring delivery logs
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DeliveryLogController : AbpController
{
    private readonly IDeliveryLogService _deliveryLogService;
    private readonly ILogger<DeliveryLogController> _logger;

    public DeliveryLogController(
        IDeliveryLogService deliveryLogService,
        ILogger<DeliveryLogController> logger)
    {
        _deliveryLogService = deliveryLogService;
        _logger = logger;
    }

    /// <summary>
    /// Get delivery logs for a user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="limit">Maximum number of logs to return</param>
    /// <returns>Delivery logs</returns>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<DeliveryLog>>> GetUserDeliveryLogs(string userId, int limit = 50)
    {
        try
        {
            var logs = await _deliveryLogService.GetDeliveryLogsForUserAsync(userId, limit);
            return Ok(logs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting delivery logs for user {UserId}", userId);
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Get delivery logs for an inbox message
    /// </summary>
    /// <param name="inboxMessageId">Inbox message ID</param>
    /// <returns>Delivery logs</returns>
    [HttpGet("inbox/{inboxMessageId}")]
    public async Task<ActionResult<List<DeliveryLog>>> GetInboxDeliveryLogs(Guid inboxMessageId)
    {
        try
        {
            var logs = await _deliveryLogService.GetDeliveryLogsForInboxMessageAsync(inboxMessageId);
            return Ok(logs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting delivery logs for inbox message {InboxMessageId}", inboxMessageId);
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Get failed delivery logs for retry
    /// </summary>
    /// <param name="maxAgeHours">Maximum age in hours</param>
    /// <param name="limit">Maximum number of logs to return</param>
    /// <returns>Failed delivery logs</returns>
    [HttpGet("failed")]
    public async Task<ActionResult<List<DeliveryLog>>> GetFailedDeliveryLogs(int maxAgeHours = 24, int limit = 100)
    {
        try
        {
            var maxAge = TimeSpan.FromHours(maxAgeHours);
            var logs = await _deliveryLogService.GetFailedDeliveryLogsForRetryAsync(maxAge, limit);
            return Ok(logs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting failed delivery logs");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Get delivery statistics
    /// </summary>
    /// <param name="fromDate">Start date (ISO format)</param>
    /// <param name="toDate">End date (ISO format)</param>
    /// <returns>Delivery statistics</returns>
    [HttpGet("statistics")]
    public async Task<ActionResult<DeliveryStatistics>> GetDeliveryStatistics(
        [FromQuery] DateTime fromDate, 
        [FromQuery] DateTime toDate)
    {
        try
        {
            if (fromDate >= toDate)
            {
                return BadRequest(new { message = "fromDate must be before toDate" });
            }

            var statistics = await _deliveryLogService.GetDeliveryStatisticsAsync(fromDate, toDate);
            return Ok(statistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting delivery statistics");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Get delivery statistics for the last 24 hours
    /// </summary>
    /// <returns>Delivery statistics</returns>
    [HttpGet("statistics/last24h")]
    public async Task<ActionResult<DeliveryStatistics>> GetLast24HourStatistics()
    {
        try
        {
            var toDate = DateTime.UtcNow;
            var fromDate = toDate.AddHours(-24);
            
            var statistics = await _deliveryLogService.GetDeliveryStatisticsAsync(fromDate, toDate);
            return Ok(statistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting last 24 hour statistics");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Clean up old delivery logs
    /// </summary>
    /// <param name="maxAgeDays">Maximum age in days</param>
    /// <returns>Number of logs cleaned up</returns>
    [HttpPost("cleanup")]
    public async Task<ActionResult> CleanupOldLogs(int maxAgeDays = 30)
    {
        try
        {
            var maxAge = TimeSpan.FromDays(maxAgeDays);
            var cleanedCount = await _deliveryLogService.CleanupOldDeliveryLogsAsync(maxAge);
            
            return Ok(new { 
                success = true, 
                message = $"Cleaned up {cleanedCount} old delivery logs",
                cleanedCount 
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cleaning up old delivery logs");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Health check for delivery log service
    /// </summary>
    /// <returns>Service status</returns>
    [HttpGet("health")]
    public ActionResult GetHealth()
    {
        return Ok(new
        {
            status = "healthy",
            service = "Delivery Log Service",
            timestamp = DateTime.UtcNow,
            features = new[]
            {
                "Delivery tracking",
                "Statistics reporting",
                "Failed delivery retry",
                "Log cleanup"
            }
        });
    }
}
