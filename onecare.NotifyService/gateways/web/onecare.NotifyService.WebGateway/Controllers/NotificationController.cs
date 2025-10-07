using Microsoft.AspNetCore.Mvc;
using onecare.NotifyService.WebGateway.Models;
using onecare.NotifyService.WebGateway.Services;
using Volo.Abp.AspNetCore.Mvc;

namespace onecare.NotifyService.WebGateway.Controllers;

/// <summary>
/// Controller for handling Firebase push notifications
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class NotificationController : AbpController
{
    private readonly IFirebaseNotificationService _notificationService;
    private readonly ILogger<NotificationController> _logger;

    public NotificationController(
        IFirebaseNotificationService notificationService,
        ILogger<NotificationController> logger)
    {
        _notificationService = notificationService;
        _logger = logger;
    }

    /// <summary>
    /// Send push notification to multiple devices
    /// </summary>
    /// <param name="request">Notification request</param>
    /// <returns>Notification response</returns>
    [HttpPost("send")]
    public async Task<ActionResult<NotificationResponse>> SendNotification([FromBody] NotificationRequest request)
    {
        try
        {
            if (request == null || request.Tokens == null || !request.Tokens.Any())
            {
                return BadRequest(new NotificationResponse
                {
                    Success = false,
                    Message = "Invalid request: tokens are required"
                });
            }

            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Body))
            {
                return BadRequest(new NotificationResponse
                {
                    Success = false,
                    Message = "Invalid request: title and body are required"
                });
            }

            _logger.LogInformation("Received notification request for {TokenCount} tokens", request.Tokens.Count);
            
            var result = await _notificationService.SendNotificationAsync(request);
            
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return StatusCode(500, result);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing notification request");
            return StatusCode(500, new NotificationResponse
            {
                Success = false,
                Message = $"Internal server error: {ex.Message}"
            });
        }
    }

    /// <summary>
    /// Send push notification to a single device
    /// </summary>
    /// <param name="token">FCM token</param>
    /// <param name="title">Notification title</param>
    /// <param name="body">Notification body</param>
    /// <param name="data">Additional data (optional)</param>
    /// <returns>Success status</returns>
    [HttpPost("send/{token}")]
    public async Task<ActionResult> SendNotification(
        string token,
        [FromQuery] string title,
        [FromQuery] string body,
        [FromBody] Dictionary<string, string>? data = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return BadRequest("Token is required");
            }

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(body))
            {
                return BadRequest("Title and body are required");
            }

            _logger.LogInformation("Sending notification to single token: {Token}", token);
            
            var success = await _notificationService.SendNotificationAsync(token, title, body, data);
            
            if (success)
            {
                return Ok(new { success = true, message = "Notification sent successfully" });
            }
            else
            {
                return StatusCode(500, new { success = false, message = "Failed to send notification" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending notification to token: {Token}", token);
            return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Health check endpoint for notification service
    /// </summary>
    /// <returns>Service status</returns>
    [HttpGet("health")]
    public ActionResult GetHealth()
    {
        return Ok(new
        {
            status = "healthy",
            service = "Firebase Notification Service",
            timestamp = DateTime.UtcNow
        });
    }
}
