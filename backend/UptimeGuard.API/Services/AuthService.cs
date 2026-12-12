using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UptimeGuard.API.Configuration;
using UptimeGuard.API.Data;
using UptimeGuard.API.DTOs;
using UptimeGuard.API.Interfaces;
using UptimeGuard.API.Models;

namespace UptimeGuard.API.Services;

/// <summary>
/// Handles administrator authentication, short-lived JWT access tokens, and rotating refresh tokens.
/// </summary>
public class AuthService : IAuthService
{
    private readonly UptimeGuardDbContext _dbContext;
    private readonly IPasswordHasher<Admin> _passwordHasher;
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UptimeGuardDbContext dbContext,
        IPasswordHasher<Admin> passwordHasher,
        IOptions<JwtSettings> jwtOptions,
        ILogger<AuthService> logger)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwtSettings = jwtOptions.Value;
        _logger = logger;
    }

    public async Task<AuthIssueResult> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var identifier = request.UsernameOrEmail.Trim();
        var lowerIdentifier = identifier.ToLowerInvariant();

        var admin = await _dbContext.Admins
            .FirstOrDefaultAsync(
                a => a.Username == identifier || a.Email == lowerIdentifier,
                cancellationToken);

        if (admin is null)
        {
            _logger.LogWarning("Failed admin login attempt for unknown identifier.");
            return new AuthIssueResult(false, null, null, null, "Invalid credentials.");
        }

        var verification = _passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Failed admin login attempt for admin ID {AdminId}.", admin.Id);
            return new AuthIssueResult(false, null, null, null, "Invalid credentials.");
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            admin.PasswordHash = _passwordHasher.HashPassword(admin, request.Password);
            admin.UpdatedAt = DateTime.UtcNow;
        }

        return await IssueTokenPairAsync(admin, null, cancellationToken);
    }

    public async Task<AuthIssueResult> RefreshAsync(string rawRefreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(rawRefreshToken))
        {
            return new AuthIssueResult(false, null, null, null, "Refresh token is missing.");
        }

        var tokenHash = ComputeSha256(rawRefreshToken);
        var existingToken = await _dbContext.RefreshTokens
            .Include(t => t.Admin)
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

        if (existingToken is null || existingToken.Admin is null)
        {
            return new AuthIssueResult(false, null, null, null, "Invalid refresh token.");
        }

        var now = DateTime.UtcNow;
        if (existingToken.RevokedAt.HasValue || existingToken.ExpiresAt <= now)
        {
            _logger.LogWarning("Attempted reuse or expired refresh token for admin ID {AdminId}.", existingToken.AdminId);
            return new AuthIssueResult(false, null, null, null, "Refresh token has expired or been revoked.");
        }

        return await IssueTokenPairAsync(existingToken.Admin, existingToken, cancellationToken);
    }

    public async Task LogoutAsync(string? rawRefreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(rawRefreshToken))
        {
            return;
        }

        var tokenHash = ComputeSha256(rawRefreshToken);
        var existingToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

        if (existingToken is not null && !existingToken.RevokedAt.HasValue)
        {
            existingToken.RevokedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<AdminProfileDto?> GetProfileAsync(int adminId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Admins
            .AsNoTracking()
            .Where(a => a.Id == adminId)
            .Select(a => new AdminProfileDto(a.Id, a.Username, a.Email, a.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<AuthIssueResult> IssueTokenPairAsync(
        Admin admin,
        RefreshToken? previousToken,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var accessMinutes = Math.Clamp(_jwtSettings.AccessTokenExpirationMinutes, 5, 60);
        var refreshDays = Math.Clamp(_jwtSettings.RefreshTokenExpirationDays, 1, 30);

        var accessExpiresAt = now.AddMinutes(accessMinutes);
        var refreshExpiresAt = now.AddDays(refreshDays);

        var rawRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var refreshTokenHash = ComputeSha256(rawRefreshToken);

        if (previousToken is not null)
        {
            previousToken.RevokedAt = now;
            previousToken.ReplacedByTokenHash = refreshTokenHash;
        }

        // Prune stale expired tokens for this admin to keep table size clean.
        var staleTokens = await _dbContext.RefreshTokens
            .Where(t => t.AdminId == admin.Id && t.ExpiresAt <= now)
            .ToListAsync(cancellationToken);
        if (staleTokens.Count > 0)
        {
            _dbContext.RefreshTokens.RemoveRange(staleTokens);
        }

        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            AdminId = admin.Id,
            TokenHash = refreshTokenHash,
            CreatedAt = now,
            ExpiresAt = refreshExpiresAt
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        var accessToken = GenerateJwtToken(admin, accessExpiresAt);
        var profile = new AdminProfileDto(admin.Id, admin.Username, admin.Email, admin.CreatedAt);
        var response = new AuthResponseDto(accessToken, accessExpiresAt, profile);

        return new AuthIssueResult(true, response, rawRefreshToken, refreshExpiresAt, null);
    }

    private string GenerateJwtToken(Admin admin, DateTime expiresAtUtc)
    {
        var keyBytes = Encoding.UTF8.GetBytes(_jwtSettings.SigningKey);
        var signingKey = new SymmetricSecurityKey(keyBytes);
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, admin.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, admin.Username),
            new Claim(JwtRegisteredClaimNames.Email, admin.Email),
            new Claim(ClaimTypes.Role, "Admin")
        };

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string ComputeSha256(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}
