namespace UptimeGuard.API.Configuration;

/// <summary>
/// Configures initial administrator provisioning from secure configuration or environment variables.
/// </summary>
public class AdminSeedSettings
{
    public const string SectionName = "AdminSeed";
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
