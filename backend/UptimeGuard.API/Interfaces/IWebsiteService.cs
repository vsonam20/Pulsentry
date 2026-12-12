using UptimeGuard.API.DTOs;

namespace UptimeGuard.API.Interfaces;

public enum WebsiteOperationErrorType
{
    None,
    Validation,
    NotFound,
    Conflict
}

public record WebsiteOperationResult<T>(
    bool Succeeded,
    T? Data,
    WebsiteOperationErrorType ErrorType,
    string? ErrorMessage
);

public interface IWebsiteService
{
    Task<IReadOnlyList<WebsiteResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<WebsiteResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<WebsiteOperationResult<WebsiteResponseDto>> CreateAsync(CreateWebsiteRequestDto request, CancellationToken cancellationToken = default);
    Task<WebsiteOperationResult<WebsiteResponseDto>> UpdateAsync(int id, UpdateWebsiteRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<WebsiteOperationResult<WebsiteResponseDto>> SetMonitoringEnabledAsync(int id, bool isEnabled, CancellationToken cancellationToken = default);
}
