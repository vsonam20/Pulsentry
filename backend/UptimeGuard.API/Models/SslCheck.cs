namespace UptimeGuard.API.Models;

/// <summary>
/// Stores TLS/SSL certificate inspection results and expiration status for HTTPS websites.
/// </summary>
public class SslCheck
{
    public long Id { get; set; }
    public int WebsiteId { get; set; }
    public DateTime CheckedAt { get; set; }
    public DateTime? CertificateExpiryDate { get; set; }
    public int? DaysRemaining { get; set; }
    public string CertificateStatus { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }

    public Website? Website { get; set; }
}
