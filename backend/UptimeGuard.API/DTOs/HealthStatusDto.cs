namespace UptimeGuard.API.DTOs;

/// <summary>
/// Represents the public system health and database connectivity status response.
/// </summary>
public record HealthStatusDto(
    string Service,
    string Status,
    string DatabaseStatus,
    DateTime TimestampUtc,
    string Environment
);
