using onecare.NotifyService.WebGateway.Models;
using onecare.NotifyService.WebGateway.Data;
using onecare.NotifyService.WebGateway.Data.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace onecare.NotifyService.WebGateway.Services;

/// <summary>
/// User device service implementation
/// </summary>
public class UserDeviceService : IUserDeviceService
{
    private readonly ILogger<UserDeviceService> _logger;
    private readonly CoreReadDbContext _coreReadDbContext;

    public UserDeviceService(
        ILogger<UserDeviceService> logger,
        CoreReadDbContext coreReadDbContext)
    {
        _logger = logger;
        _coreReadDbContext = coreReadDbContext;
    }

    public async Task<List<string>> GetFcmTokensForUserAsync(string userId)
    {
        try
        {
            if (!Guid.TryParse(userId, out var userGuid))
            {
                _logger.LogWarning("Invalid user ID format: {UserId}", userId);
                return new List<string>();
            }

            var fcmTokens = await _coreReadDbContext.AppUserDevices
                .Where(d => d.UserId == userGuid && d.IsActive && !string.IsNullOrEmpty(d.FcmToken))
                .Select(d => d.FcmToken)
                .ToListAsync();

            _logger.LogInformation("Retrieved {TokenCount} FCM tokens for user {UserId}", fcmTokens.Count, userId);
            return fcmTokens;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting FCM tokens for user {UserId}", userId);
            return new List<string>();
        }
    }

    public async Task<Dictionary<string, List<string>>> GetFcmTokensForUsersAsync(List<string> userIds)
    {
        var result = new Dictionary<string, List<string>>();
        
        foreach (var userId in userIds)
        {
            try
            {
                var tokens = await GetFcmTokensForUserAsync(userId);
                result[userId] = tokens;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting FCM tokens for user {UserId}", userId);
                result[userId] = new List<string>();
            }
        }

        return result;
    }

    public async Task<List<UserDevice>> GetUserDevicesAsync(string userId)
    {
        try
        {
            if (!Guid.TryParse(userId, out var userGuid))
            {
                _logger.LogWarning("Invalid user ID format: {UserId}", userId);
                return new List<UserDevice>();
            }

            var devices = await _coreReadDbContext.AppUserDevices
                .Where(d => d.UserId == userGuid && d.IsActive)
                .Select(d => new UserDevice
                {
                    DeviceId = d.DeviceId,
                    UserId = d.UserId.ToString(),
                    FcmToken = d.FcmToken,
                    DeviceType = d.DeviceType,
                    DeviceName = d.DeviceName,
                    AppVersion = d.AppVersion,
                    OsVersion = d.OsVersion,
                    IsActive = d.IsActive,
                    LastUpdated = d.LastUpdated,
                    CreatedAt = d.CreatedAt
                })
                .ToListAsync();

            _logger.LogInformation("Retrieved {DeviceCount} devices for user {UserId}", devices.Count, userId);
            return devices;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user devices for user {UserId}", userId);
            return new List<UserDevice>();
        }
    }

    public async Task<bool> RegisterDeviceAsync(UserDevice device)
    {
        // This service is read-only for OneCare Core database
        // Device registration should be handled by OneCare Core
        _logger.LogWarning("Device registration is not supported in NotifyService. Use OneCare Core for device registration.");
        return false;
    }

    public async Task<bool> RemoveFcmTokenAsync(string userId, string fcmToken)
    {
        // This service is read-only for OneCare Core database
        // Token removal should be handled by OneCare Core
        _logger.LogWarning("FCM token removal is not supported in NotifyService. Use OneCare Core for token management.");
        return false;
    }

    public async Task<bool> DeactivateDeviceAsync(string deviceId)
    {
        // This service is read-only for OneCare Core database
        // Device deactivation should be handled by OneCare Core
        _logger.LogWarning("Device deactivation is not supported in NotifyService. Use OneCare Core for device management.");
        return false;
    }
}
