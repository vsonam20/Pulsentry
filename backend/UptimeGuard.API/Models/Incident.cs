namespace UptimeGuard.API.Models;

/// <summary>
/// Tracks an observed availability or performance incident from detection through recovery.
/// </summary>
public class Incident
{
    public int Id { get; set; }
    public int WebsiteId { get; set; }
    public string IncidentType { get; set; } = string.Empty;
    public DateTime DetectedAt { get; set; }
    public DateTime? RecoveredAt { get; set; }
    public int? DurationSeconds { get; set; }
    public string Status { get; set; } = "Open";
    public string Description { get; set; } = string.Empty;

    public Website? Website { get; set; }
    public ICollection<NotificationLog> NotificationLogs { get; set; } = new List<NotificationLog>();
}
