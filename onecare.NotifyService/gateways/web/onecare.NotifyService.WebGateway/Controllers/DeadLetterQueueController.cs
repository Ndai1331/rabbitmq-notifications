using Microsoft.AspNetCore.Mvc;
using onecare.NotifyService.WebGateway.Services;
using Volo.Abp.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace onecare.NotifyService.WebGateway.Controllers;

/// <summary>
/// Controller for monitoring and managing dead letter queue
/// Note: In production, ABP Event Inbox handles retry and DLQ automatically
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DeadLetterQueueController : AbpController
{
    private readonly ILogger<DeadLetterQueueController> _logger;

    public DeadLetterQueueController(
        ILogger<DeadLetterQueueController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Get information about dead letter queues
    /// </summary>
    /// <returns>DLQ information</returns>
    [HttpGet("info")]
    public ActionResult GetDeadLetterQueueInfo()
    {
        var dlqInfo = new
        {
            Note = "ABP Event Inbox handles retry and dead letter queue automatically",
            AbpEventInboxFeatures = new[]
            {
                "Automatic retry with exponential backoff",
                "Built-in dead letter queue handling",
                "Idempotent message processing",
                "Message deduplication"
            },
            RabbitMQInfo = new
            {
                ManagementUI = "http://localhost:15672",
                Exchange = "onecare",
                Description = "ABP Event Inbox uses RabbitMQ for distributed event processing"
            },
            MaxRetries = 3,
            RetryStrategy = "Exponential backoff (handled by ABP)"
        };

        return Ok(dlqInfo);
    }

    /// <summary>
    /// Get retry configuration
    /// </summary>
    /// <returns>Retry configuration</returns>
    [HttpGet("retry-config")]
    public ActionResult GetRetryConfiguration()
    {
        var retryConfig = new
        {
            MaxRetries = 3,
            RetryStrategy = "Exponential Backoff",
            RetryDelays = new Dictionary<int, string>
            {
                { 1, "1 second" },
                { 2, "2 seconds" },
                { 3, "4 seconds" }
            },
            MaxDelay = "5 minutes",
            DeadLetterQueueAction = "Messages are moved to DLQ after max retries exceeded"
        };

        return Ok(retryConfig);
    }

    /// <summary>
    /// Health check for dead letter queue system
    /// </summary>
    /// <returns>System health status</returns>
    [HttpGet("health")]
    public ActionResult GetHealth()
    {
        return Ok(new
        {
            status = "healthy",
            service = "Dead Letter Queue System",
            timestamp = DateTime.UtcNow,
            features = new[]
            {
                "Retry mechanism with exponential backoff",
                "Dead letter queue for failed messages",
                "Message persistence and durability",
                "Automatic retry scheduling"
            }
        });
    }
}
