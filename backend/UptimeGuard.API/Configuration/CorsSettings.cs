namespace UptimeGuard.API.Configuration;

/// <summary>
/// Configures approved frontend origins for Cross-Origin Resource Sharing (CORS).
/// </summary>
public class CorsSettings
{
    public const string SectionName = "Cors";
    public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
}
