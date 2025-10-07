using Microsoft.AspNetCore.Mvc;
using onecare.NotifyService.WebGateway.Models.Events;
using onecare.NotifyService.WebGateway.Services;
using Volo.Abp.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.EventBus.Distributed;

namespace onecare.NotifyService.WebGateway.Controllers;

/// <summary>
/// Controller for handling OneCare events from external systems (for testing purposes)
/// Note: In production, events come from ABP Outbox Pattern automatically
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class EventController : AbpController
{
    private readonly IDistributedEventBus _distributedEventBus;
    private readonly ILogger<EventController> _logger;

    public EventController(
        IDistributedEventBus distributedEventBus,
        ILogger<EventController> logger)
    {
        _distributedEventBus = distributedEventBus;
        _logger = logger;
    }

    /// <summary>
    /// Publish appointment created event
    /// </summary>
    /// <param name="eventData">Appointment created event data</param>
    /// <returns>Success status</returns>
    [HttpPost("appointment/created")]
    public async Task<ActionResult> PublishAppointmentCreated([FromBody] AppointmentCreatedEvent eventData)
    {
        try
        {
            // Use ABP Distributed Event Bus for publishing
            await _distributedEventBus.PublishAsync(eventData);
            
            _logger.LogInformation("Appointment created event published for user {UserId}", eventData.UserId);
            return Ok(new { 
                success = true, 
                message = "Event published successfully (test mode)",
                note = "In production, ABP Outbox Pattern handles this automatically"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing appointment created event");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Publish appointment cancelled event
    /// </summary>
    /// <param name="eventData">Appointment cancelled event data</param>
    /// <returns>Success status</returns>
    [HttpPost("appointment/cancelled")]
    public async Task<ActionResult> PublishAppointmentCancelled([FromBody] AppointmentCancelledEvent eventData)
    {
        try
        {
            // Use ABP Distributed Event Bus for publishing
            await _distributedEventBus.PublishAsync(eventData);
            
            _logger.LogInformation("Appointment cancelled event published for user {UserId}", eventData.UserId);
            return Ok(new { 
                success = true, 
                message = "Event published successfully (test mode)",
                note = "In production, ABP Outbox Pattern handles this automatically"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing appointment cancelled event");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Publish document signed event
    /// </summary>
    /// <param name="eventData">Document signed event data</param>
    /// <returns>Success status</returns>
    [HttpPost("document/signed")]
    public async Task<ActionResult> PublishDocumentSigned([FromBody] DocumentSignedEvent eventData)
    {
        try
        {
            // Use ABP Distributed Event Bus for publishing
            await _distributedEventBus.PublishAsync(eventData);
            
            _logger.LogInformation("Document signed event published for user {UserId}", eventData.UserId);
            return Ok(new { 
                success = true, 
                message = "Event published successfully (test mode)",
                note = "In production, ABP Outbox Pattern handles this automatically"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing document signed event");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Publish proxy authorization granted event
    /// </summary>
    /// <param name="eventData">Proxy authorization granted event data</param>
    /// <returns>Success status</returns>
    [HttpPost("proxy/authorization/granted")]
    public async Task<ActionResult> PublishProxyAuthorizationGranted([FromBody] ProxyAuthorizationGrantedEvent eventData)
    {
        try
        {
            // Use ABP Distributed Event Bus for publishing
            await _distributedEventBus.PublishAsync(eventData);
            
            _logger.LogInformation("Proxy authorization granted event published for user {UserId}", eventData.UserId);
            return Ok(new { 
                success = true, 
                message = "Event published successfully (test mode)",
                note = "In production, ABP Outbox Pattern handles this automatically"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing proxy authorization granted event");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Publish proxy authorization revoked event
    /// </summary>
    /// <param name="eventData">Proxy authorization revoked event data</param>
    /// <returns>Success status</returns>
    [HttpPost("proxy/authorization/revoked")]
    public async Task<ActionResult> PublishProxyAuthorizationRevoked([FromBody] ProxyAuthorizationRevokedEvent eventData)
    {
        try
        {
            // Use ABP Distributed Event Bus for publishing
            await _distributedEventBus.PublishAsync(eventData);
            
            _logger.LogInformation("Proxy authorization revoked event published for user {UserId}", eventData.UserId);
            return Ok(new { 
                success = true, 
                message = "Event published successfully (test mode)",
                note = "In production, ABP Outbox Pattern handles this automatically"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing proxy authorization revoked event");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Health check endpoint for event service
    /// </summary>
    /// <returns>Service status</returns>
    [HttpGet("health")]
    public ActionResult GetHealth()
    {
        return Ok(new
        {
            status = "healthy",
            service = "OneCare Event Service",
            timestamp = DateTime.UtcNow
        });
    }
}
