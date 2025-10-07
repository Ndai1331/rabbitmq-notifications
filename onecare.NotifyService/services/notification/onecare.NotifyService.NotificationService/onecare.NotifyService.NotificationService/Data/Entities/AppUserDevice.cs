using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace onecare.NotifyService.WebGateway.Data.Entities;

/// <summary>
/// AppUserDevice entity from OneCare Core database (DB A)
/// </summary>
[Table("AppUserDevices")]
public class AppUserDevice
{
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// User ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Device ID
    /// </summary>
    public string DeviceId { get; set; } = string.Empty;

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

    /// <summary>
    /// Last login timestamp
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// Device platform (iOS, Android, Web)
    /// </summary>
    public string? Platform { get; set; }

    /// <summary>
    /// Device manufacturer
    /// </summary>
    public string? Manufacturer { get; set; }

    /// <summary>
    /// Device model
    /// </summary>
    public string? Model { get; set; }
}
