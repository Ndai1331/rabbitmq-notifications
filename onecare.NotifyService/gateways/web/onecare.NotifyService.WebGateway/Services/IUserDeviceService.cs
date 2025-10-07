using onecare.NotifyService.WebGateway.Models;

namespace onecare.NotifyService.WebGateway.Services;

/// <summary>
/// Service for managing user devices and FCM tokens
/// </summary>
public interface IUserDeviceService
{
    /// <summary>
    /// Get FCM tokens for a specific user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>List of active FCM tokens</returns>
    Task<List<string>> GetFcmTokensForUserAsync(string userId);

    /// <summary>
    /// Get FCM tokens for multiple users
    /// </summary>
    /// <param name="userIds">List of user IDs</param>
    /// <returns>Dictionary of user ID to FCM tokens</returns>
    Task<Dictionary<string, List<string>>> GetFcmTokensForUsersAsync(List<string> userIds);

    /// <summary>
    /// Get all active user devices for a user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>List of user devices</returns>
    Task<List<UserDevice>> GetUserDevicesAsync(string userId);

    /// <summary>
    /// Register or update user device
    /// </summary>
    /// <param name="device">User device information</param>
    /// <returns>Success status</returns>
    Task<bool> RegisterDeviceAsync(UserDevice device);

    /// <summary>
    /// Remove FCM token (when token is invalid)
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="fcmToken">FCM token to remove</param>
    /// <returns>Success status</returns>
    Task<bool> RemoveFcmTokenAsync(string userId, string fcmToken);

    /// <summary>
    /// Deactivate device
    /// </summary>
    /// <param name="deviceId">Device ID</param>
    /// <returns>Success status</returns>
    Task<bool> DeactivateDeviceAsync(string deviceId);
}
