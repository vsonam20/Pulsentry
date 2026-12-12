using System.ComponentModel.DataAnnotations;

namespace UptimeGuard.API.DTOs;

public record WebsiteResponseDto(
    int Id,
    string Name,
    string Url,
    string? Description,
    int MonitoringIntervalMinutes,
    int SlowResponseThresholdMs,
    string ExpectedStatusPolicy,
    bool IsMonitoringEnabled,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    WebsiteLatestStatusDto? LatestStatus = null
);

public record WebsiteLatestStatusDto(
    DateTime CheckedAt,
    int? HttpStatusCode,
    int ResponseTimeMs,
    bool IsAvailable,
    bool IsSlow,
    string? ErrorMessage
);

public record CreateWebsiteRequestDto
{
    [Required(ErrorMessage = "Website name is required.")]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Website URL is required.")]
    [StringLength(500)]
    public string Url { get; init; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; init; }

    [Range(1, 1440, ErrorMessage = "Monitoring interval must be between 1 and 1440 minutes.")]
    public int MonitoringIntervalMinutes { get; init; } = 5;

    [Range(100, 60000, ErrorMessage = "Slow response threshold must be between 100 and 60000 ms.")]
    public int SlowResponseThresholdMs { get; init; } = 2000;

    [Required(ErrorMessage = "Expected status policy is required.")]
    [StringLength(100)]
    public string ExpectedStatusPolicy { get; init; } = "2xx";

    public bool IsMonitoringEnabled { get; init; } = true;
}

public record UpdateWebsiteRequestDto
{
    [Required(ErrorMessage = "Website name is required.")]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Website URL is required.")]
    [StringLength(500)]
    public string Url { get; init; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; init; }

    [Range(1, 1440, ErrorMessage = "Monitoring interval must be between 1 and 1440 minutes.")]
    public int MonitoringIntervalMinutes { get; init; } = 5;

    [Range(100, 60000, ErrorMessage = "Slow response threshold must be between 100 and 60000 ms.")]
    public int SlowResponseThresholdMs { get; init; } = 2000;

    [Required(ErrorMessage = "Expected status policy is required.")]
    [StringLength(100)]
    public string ExpectedStatusPolicy { get; init; } = "2xx";

    public bool IsMonitoringEnabled { get; init; } = true;
}

public record ToggleMonitoringRequestDto(bool IsMonitoringEnabled);
