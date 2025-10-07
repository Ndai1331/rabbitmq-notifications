using Microsoft.AspNetCore.Mvc;
using onecare.NotifyService.WebGateway.Models.Events;
using onecare.NotifyService.WebGateway.Services;
using Volo.Abp.AspNetCore.Mvc;
using System.Text.Json;

namespace onecare.NotifyService.WebGateway.Controllers;

/// <summary>
/// Controller for handling events from ABP Outbox Pattern
/// Note: This controller is for testing purposes only. In production, ABP Event Inbox will automatically handle events.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AbpOutboxController : AbpController
{
    private readonly NotificationEventHandler _eventHandler;
    private readonly ILogger<AbpOutboxController> _logger;

    public AbpOutboxController(
        NotificationEventHandler eventHandler,
        ILogger<AbpOutboxController> logger)
    {
        _eventHandler = eventHandler;
        _logger = logger;
    }

    /// <summary>
    /// Handle appointment created event from ABP Outbox
    /// </summary>
    /// <param name="messageId">Unique message ID from ABP Outbox</param>
    /// <param name="eventData">Appointment created event data</param>
    /// <returns>Processing result</returns>
    [HttpPost("appointment/created")]
    public async Task<ActionResult> HandleAppointmentCreated(
        [FromHeader(Name = "X-Message-Id")] string messageId,
        [FromBody] AppointmentCreatedEvent eventData)
    {
        try
        {
            // For testing purposes only - call the event handler directly
            // In production, ABP Event Inbox will automatically handle this
            await _eventHandler.HandleEventAsync(eventData);

            return Ok(new { 
                success = true, 
                message = "Event processed successfully (test mode)",
                note = "In production, ABP Event Inbox handles this automatically"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing appointment created event from ABP Outbox");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Handle appointment cancelled event from ABP Outbox
    /// </summary>
    /// <param name="messageId">Unique message ID from ABP Outbox</param>
    /// <param name="eventData">Appointment cancelled event data</param>
    /// <returns>Processing result</returns>
    [HttpPost("appointment/cancelled")]
    public async Task<ActionResult> HandleAppointmentCancelled(
        [FromHeader(Name = "X-Message-Id")] string messageId,
        [FromBody] AppointmentCancelledEvent eventData)
    {
        try
        {
            // For testing purposes only - call the event handler directly
            // In production, ABP Event Inbox will automatically handle this
            await _eventHandler.HandleEventAsync(eventData);

            return Ok(new { 
                success = true, 
                message = "Event processed successfully (test mode)",
                note = "In production, ABP Event Inbox handles this automatically"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing appointment cancelled event from ABP Outbox");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Handle document signed event from ABP Outbox
    /// </summary>
    /// <param name="messageId">Unique message ID from ABP Outbox</param>
    /// <param name="eventData">Document signed event data</param>
    /// <returns>Processing result</returns>
    [HttpPost("document/signed")]
    public async Task<ActionResult> HandleDocumentSigned(
        [FromHeader(Name = "X-Message-Id")] string messageId,
        [FromBody] DocumentSignedEvent eventData)
    {
        try
        {
            // For testing purposes only - call the event handler directly
            // In production, ABP Event Inbox will automatically handle this
            await _eventHandler.HandleEventAsync(eventData);

            return Ok(new { 
                success = true, 
                message = "Event processed successfully (test mode)",
                note = "In production, ABP Event Inbox handles this automatically"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing document signed event from ABP Outbox");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Handle proxy authorization granted event from ABP Outbox
    /// </summary>
    /// <param name="messageId">Unique message ID from ABP Outbox</param>
    /// <param name="eventData">Proxy authorization granted event data</param>
    /// <returns>Processing result</returns>
    [HttpPost("proxy/authorization/granted")]
    public async Task<ActionResult> HandleProxyAuthorizationGranted(
        [FromHeader(Name = "X-Message-Id")] string messageId,
        [FromBody] ProxyAuthorizationGrantedEvent eventData)
    {
        try
        {
            // For testing purposes only - call the event handler directly
            // In production, ABP Event Inbox will automatically handle this
            await _eventHandler.HandleEventAsync(eventData);

            return Ok(new { 
                success = true, 
                message = "Event processed successfully (test mode)",
                note = "In production, ABP Event Inbox handles this automatically"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing proxy authorization granted event from ABP Outbox");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Handle proxy authorization revoked event from ABP Outbox
    /// </summary>
    /// <param name="messageId">Unique message ID from ABP Outbox</param>
    /// <param name="eventData">Proxy authorization revoked event data</param>
    /// <returns>Processing result</returns>
    [HttpPost("proxy/authorization/revoked")]
    public async Task<ActionResult> HandleProxyAuthorizationRevoked(
        [FromHeader(Name = "X-Message-Id")] string messageId,
        [FromBody] ProxyAuthorizationRevokedEvent eventData)
    {
        try
        {
            // For testing purposes only - call the event handler directly
            // In production, ABP Event Inbox will automatically handle this
            await _eventHandler.HandleEventAsync(eventData);

            return Ok(new { 
                success = true, 
                message = "Event processed successfully (test mode)",
                note = "In production, ABP Event Inbox handles this automatically"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing proxy authorization revoked event from ABP Outbox");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Get inbox message status
    /// </summary>
    /// <param name="messageId">Message ID</param>
    /// <returns>Message status</returns>
    [HttpGet("inbox/{messageId}")]
    public async Task<ActionResult> GetInboxMessageStatus(string messageId)
    {
        try
        {
            // In production, ABP Event Inbox handles message tracking automatically
            // This is a simplified response for testing purposes
            return Ok(new
            {
                messageId = messageId,
                note = "ABP Event Inbox handles message tracking automatically in production",
                status = "handled_by_abp_inbox",
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting inbox message status: {MessageId}", messageId);
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Health check for ABP Outbox integration
    /// </summary>
    /// <returns>Service status</returns>
    [HttpGet("health")]
    public ActionResult GetHealth()
    {
        return Ok(new
        {
            status = "healthy",
            service = "ABP Outbox Integration",
            timestamp = DateTime.UtcNow,
            features = new[]
            {
                "Idempotent message processing",
                "Inbox pattern implementation",
                "Background job processing",
                "FCM batch notifications"
            }
        });
    }
}
