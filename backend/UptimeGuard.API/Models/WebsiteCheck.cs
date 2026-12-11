namespace UptimeGuard.API.Models;

/// <summary>
/// Records the outcome of a single scheduled or on-demand monitoring check for a website.
/// </summary>
public class WebsiteCheck
{
    public long Id { get; set; }
    public int WebsiteId { get; set; }
    public DateTime CheckedAt { get; set; }
    public int? HttpStatusCode { get; set; }
    public int ResponseTimeMs { get; set; }
    public bool IsAvailable { get; set; }
    public bool IsSlow { get; set; }
    public string? ErrorMessage { get; set; }

    public Website? Website { get; set; }
}
