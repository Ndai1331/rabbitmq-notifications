namespace onecare.NotifyService.WebGateway.Models.Events;

/// <summary>
/// Base class for all OneCare events
/// </summary>
public abstract class OneCareEvent
{
    /// <summary>
    /// Unique event ID
    /// </summary>
    public string EventId { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Event timestamp
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// User ID who triggered the event
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// User's FCM token for sending notification
    /// </summary>
    public string? FcmToken { get; set; }

    /// <summary>
    /// Event type
    /// </summary>
    public abstract string EventType { get; }
}

/// <summary>
/// Event when appointment is created
/// </summary>
public class AppointmentCreatedEvent : OneCareEvent
{
    public override string EventType => "appointment.created";

    /// <summary>
    /// Appointment ID
    /// </summary>
    public string AppointmentId { get; set; } = string.Empty;

    /// <summary>
    /// Doctor name
    /// </summary>
    public string DoctorName { get; set; } = string.Empty;

    /// <summary>
    /// Appointment date and time
    /// </summary>
    public DateTime AppointmentDateTime { get; set; }

    /// <summary>
    /// Hospital/clinic name
    /// </summary>
    public string HospitalName { get; set; } = string.Empty;

    /// <summary>
    /// Patient name
    /// </summary>
    public string PatientName { get; set; } = string.Empty;
}

/// <summary>
/// Event when appointment is cancelled
/// </summary>
public class AppointmentCancelledEvent : OneCareEvent
{
    public override string EventType => "appointment.cancelled";

    /// <summary>
    /// Appointment ID
    /// </summary>
    public string AppointmentId { get; set; } = string.Empty;

    /// <summary>
    /// Doctor name
    /// </summary>
    public string DoctorName { get; set; } = string.Empty;

    /// <summary>
    /// Appointment date and time
    /// </summary>
    public DateTime AppointmentDateTime { get; set; }

    /// <summary>
    /// Cancellation reason
    /// </summary>
    public string? CancellationReason { get; set; }

    /// <summary>
    /// Patient name
    /// </summary>
    public string PatientName { get; set; } = string.Empty;
}

/// <summary>
/// Event when document is signed successfully
/// </summary>
public class DocumentSignedEvent : OneCareEvent
{
    public override string EventType => "document.signed";

    /// <summary>
    /// Document ID
    /// </summary>
    public string DocumentId { get; set; } = string.Empty;

    /// <summary>
    /// Document title
    /// </summary>
    public string DocumentTitle { get; set; } = string.Empty;

    /// <summary>
    /// Document type
    /// </summary>
    public string DocumentType { get; set; } = string.Empty;

    /// <summary>
    /// Signing timestamp
    /// </summary>
    public DateTime SignedAt { get; set; }

    /// <summary>
    /// Document owner name
    /// </summary>
    public string OwnerName { get; set; } = string.Empty;
}

/// <summary>
/// Event when proxy authorization is granted
/// </summary>
public class ProxyAuthorizationGrantedEvent : OneCareEvent
{
    public override string EventType => "proxy.authorization.granted";

    /// <summary>
    /// Authorization ID
    /// </summary>
    public string AuthorizationId { get; set; } = string.Empty;

    /// <summary>
    /// Proxy person name
    /// </summary>
    public string ProxyName { get; set; } = string.Empty;

    /// <summary>
    /// Authorized person name
    /// </summary>
    public string AuthorizedPersonName { get; set; } = string.Empty;

    /// <summary>
    /// Authorization granted date
    /// </summary>
    public DateTime GrantedAt { get; set; }

    /// <summary>
    /// Authorization permissions
    /// </summary>
    public List<string> Permissions { get; set; } = new();

    /// <summary>
    /// Authorization expiry date
    /// </summary>
    public DateTime? ExpiryDate { get; set; }
}

/// <summary>
/// Event when proxy authorization is revoked
/// </summary>
public class ProxyAuthorizationRevokedEvent : OneCareEvent
{
    public override string EventType => "proxy.authorization.revoked";

    /// <summary>
    /// Authorization ID
    /// </summary>
    public string AuthorizationId { get; set; } = string.Empty;

    /// <summary>
    /// Proxy person name
    /// </summary>
    public string ProxyName { get; set; } = string.Empty;

    /// <summary>
    /// Authorized person name
    /// </summary>
    public string AuthorizedPersonName { get; set; } = string.Empty;

    /// <summary>
    /// Revocation date
    /// </summary>
    public DateTime RevokedAt { get; set; }

    /// <summary>
    /// Revocation reason
    /// </summary>
    public string? RevocationReason { get; set; }
}
