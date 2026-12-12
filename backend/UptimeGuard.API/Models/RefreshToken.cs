namespace UptimeGuard.API.Models;

/// <summary>
/// Stores hashed refresh tokens to support short-lived JWT rotation without long-lived browser storage.
/// </summary>
public class RefreshToken
{
    public long Id { get; set; }
    public int AdminId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? ReplacedByTokenHash { get; set; }

    public Admin? Admin { get; set; }
}
