namespace UptimeGuard.API.Models;

/// <summary>
/// Audits email notifications dispatched for downtime, recovery, slow responses, or SSL expiration.
/// </summary>
public class NotificationLog
{
    public long Id { get; set; }
    public int WebsiteId { get; set; }
    public int? IncidentId { get; set; }
    public string NotificationType { get; set; } = string.Empty;
    public string Recipient { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public string DeliveryStatus { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }

    public Website? Website { get; set; }
    public Incident? Incident { get; set; }
}
