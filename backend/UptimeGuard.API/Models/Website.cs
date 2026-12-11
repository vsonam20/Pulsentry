namespace UptimeGuard.API.Models;

/// <summary>
/// Represents a website registered for automated availability, performance, and SSL monitoring.
/// </summary>
public class Website
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int MonitoringIntervalMinutes { get; set; } = 5;
    public int SlowResponseThresholdMs { get; set; } = 2000;
    public string ExpectedStatusPolicy { get; set; } = "2xx";
    public bool IsMonitoringEnabled { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<WebsiteCheck> WebsiteChecks { get; set; } = new List<WebsiteCheck>();
    public ICollection<Incident> Incidents { get; set; } = new List<Incident>();
    public ICollection<NotificationLog> NotificationLogs { get; set; } = new List<NotificationLog>();
    public ICollection<SslCheck> SslChecks { get; set; } = new List<SslCheck>();
}
