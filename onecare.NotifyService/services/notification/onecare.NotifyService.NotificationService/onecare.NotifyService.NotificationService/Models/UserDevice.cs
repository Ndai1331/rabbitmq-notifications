namespace onecare.NotifyService.WebGateway.Models;

/// <summary>
/// User device information for FCM notifications
/// </summary>
public class UserDevice
{
    /// <summary>
    /// Device ID
    /// </summary>
    public string DeviceId { get; set; } = string.Empty;

    /// <summary>
    /// User ID
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// FCM token
    /// </summary>
    public string FcmToken { get; set; } = string.Empty;

    /// <summary>
    /// Device type (iOS, Android, Web)
    /// </summary>
    public string DeviceType { get; set; } = string.Empty;

    /// <summary>
    /// Device name/model
    /// </summary>
    public string? DeviceName { get; set; }

    /// <summary>
    /// App version
    /// </summary>
    public string? AppVersion { get; set; }

    /// <summary>
    /// OS version
    /// </summary>
    public string? OsVersion { get; set; }

    /// <summary>
    /// Is device active
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Last updated timestamp
    /// </summary>
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Created timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
