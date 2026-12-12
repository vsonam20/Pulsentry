using System.ComponentModel.DataAnnotations;

namespace UptimeGuard.API.DTOs;

public record LoginRequestDto
{
    [Required(ErrorMessage = "Username or email is required.")]
    [StringLength(255)]
    public string UsernameOrEmail { get; init; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(200, MinimumLength = 1)]
    public string Password { get; init; } = string.Empty;
}

public record AdminProfileDto(
    int Id,
    string Username,
    string Email,
    DateTime CreatedAt
);

public record AuthResponseDto(
    string AccessToken,
    DateTime ExpiresAtUtc,
    AdminProfileDto Admin
);
