using UptimeGuard.API.DTOs;

namespace UptimeGuard.API.Interfaces;

public record AuthIssueResult(
    bool Succeeded,
    AuthResponseDto? Response,
    string? RawRefreshToken,
    DateTime? RefreshExpiresAtUtc,
    string? ErrorMessage
);

public interface IAuthService
{
    Task<AuthIssueResult> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
    Task<AuthIssueResult> RefreshAsync(string rawRefreshToken, CancellationToken cancellationToken = default);
    Task LogoutAsync(string? rawRefreshToken, CancellationToken cancellationToken = default);
    Task<AdminProfileDto?> GetProfileAsync(int adminId, CancellationToken cancellationToken = default);
}
