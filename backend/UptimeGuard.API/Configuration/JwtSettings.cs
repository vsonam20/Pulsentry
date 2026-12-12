namespace UptimeGuard.API.Configuration;

/// <summary>
/// Configures JWT bearer signing and token lifetime policies.
/// </summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; } = "UptimeGuard.API";
    public string Audience { get; set; } = "UptimeGuard.UI";
    public string SigningKey { get; set; } = string.Empty;
    public int AccessTokenExpirationMinutes { get; set; } = 15;
    public int RefreshTokenExpirationDays { get; set; } = 7;
}
