using Microsoft.EntityFrameworkCore;
using UptimeGuard.API.Data;
using UptimeGuard.API.DTOs;
using UptimeGuard.API.Interfaces;
using UptimeGuard.API.Models;
using UptimeGuard.API.Validators;

namespace UptimeGuard.API.Services;

/// <summary>
/// Manages monitored website registration, configuration updates, duplicate prevention, and pause/resume controls.
/// </summary>
public class WebsiteService : IWebsiteService
{
    private readonly UptimeGuardDbContext _dbContext;

    public WebsiteService(UptimeGuardDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<WebsiteResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var websites = await _dbContext.Websites
            .AsNoTracking()
            .OrderBy(w => w.Name)
            .Select(w => new
            {
                Website = w,
                LatestCheck = w.WebsiteChecks
                    .OrderByDescending(c => c.CheckedAt)
                    .Select(c => new WebsiteLatestStatusDto(
                        c.CheckedAt,
                        c.HttpStatusCode,
                        c.ResponseTimeMs,
                        c.IsAvailable,
                        c.IsSlow,
                        c.ErrorMessage))
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return websites
            .Select(x => MapToDto(x.Website, x.LatestCheck))
            .ToList();
    }

    public async Task<WebsiteResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.Websites
            .AsNoTracking()
            .Where(w => w.Id == id)
            .Select(w => new
            {
                Website = w,
                LatestCheck = w.WebsiteChecks
                    .OrderByDescending(c => c.CheckedAt)
                    .Select(c => new WebsiteLatestStatusDto(
                        c.CheckedAt,
                        c.HttpStatusCode,
                        c.ResponseTimeMs,
                        c.IsAvailable,
                        c.IsSlow,
                        c.ErrorMessage))
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);

        return item is null ? null : MapToDto(item.Website, item.LatestCheck);
    }

    public async Task<WebsiteOperationResult<WebsiteResponseDto>> CreateAsync(
        CreateWebsiteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!WebsiteValidator.TryNormalizeHttpUrl(request.Url, out var normalizedUrl, out var urlError))
        {
            return Fail(WebsiteOperationErrorType.Validation, urlError!);
        }

        if (!WebsiteValidator.TryNormalizeStatusPolicy(request.ExpectedStatusPolicy, out var normalizedPolicy, out var policyError))
        {
            return Fail(WebsiteOperationErrorType.Validation, policyError!);
        }

        var duplicateExists = await _dbContext.Websites
            .AnyAsync(w => w.Url == normalizedUrl, cancellationToken);

        if (duplicateExists)
        {
            return Fail(WebsiteOperationErrorType.Conflict, $"A monitored website with URL '{normalizedUrl}' already exists.");
        }

        var now = DateTime.UtcNow;
        var website = new Website
        {
            Name = request.Name.Trim(),
            Url = normalizedUrl,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            MonitoringIntervalMinutes = request.MonitoringIntervalMinutes,
            SlowResponseThresholdMs = request.SlowResponseThresholdMs,
            ExpectedStatusPolicy = normalizedPolicy,
            IsMonitoringEnabled = request.IsMonitoringEnabled,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.Websites.Add(website);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new WebsiteOperationResult<WebsiteResponseDto>(
            true,
            MapToDto(website, null),
            WebsiteOperationErrorType.None,
            null);
    }

    public async Task<WebsiteOperationResult<WebsiteResponseDto>> UpdateAsync(
        int id,
        UpdateWebsiteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var website = await _dbContext.Websites
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

        if (website is null)
        {
            return Fail(WebsiteOperationErrorType.NotFound, "Monitored website not found.");
        }

        if (!WebsiteValidator.TryNormalizeHttpUrl(request.Url, out var normalizedUrl, out var urlError))
        {
            return Fail(WebsiteOperationErrorType.Validation, urlError!);
        }

        if (!WebsiteValidator.TryNormalizeStatusPolicy(request.ExpectedStatusPolicy, out var normalizedPolicy, out var policyError))
        {
            return Fail(WebsiteOperationErrorType.Validation, policyError!);
        }

        var duplicateExists = await _dbContext.Websites
            .AnyAsync(w => w.Url == normalizedUrl && w.Id != id, cancellationToken);

        if (duplicateExists)
        {
            return Fail(WebsiteOperationErrorType.Conflict, $"Another monitored website already uses URL '{normalizedUrl}'.");
        }

        website.Name = request.Name.Trim();
        website.Url = normalizedUrl;
        website.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        website.MonitoringIntervalMinutes = request.MonitoringIntervalMinutes;
        website.SlowResponseThresholdMs = request.SlowResponseThresholdMs;
        website.ExpectedStatusPolicy = normalizedPolicy;
        website.IsMonitoringEnabled = request.IsMonitoringEnabled;
        website.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var updated = await GetByIdAsync(id, cancellationToken);
        return new WebsiteOperationResult<WebsiteResponseDto>(
            true,
            updated,
            WebsiteOperationErrorType.None,
            null);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var website = await _dbContext.Websites
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

        if (website is null)
        {
            return false;
        }

        _dbContext.Websites.Remove(website);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<WebsiteOperationResult<WebsiteResponseDto>> SetMonitoringEnabledAsync(
        int id,
        bool isEnabled,
        CancellationToken cancellationToken = default)
    {
        var website = await _dbContext.Websites
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

        if (website is null)
        {
            return Fail(WebsiteOperationErrorType.NotFound, "Monitored website not found.");
        }

        website.IsMonitoringEnabled = isEnabled;
        website.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var updated = await GetByIdAsync(id, cancellationToken);
        return new WebsiteOperationResult<WebsiteResponseDto>(
            true,
            updated,
            WebsiteOperationErrorType.None,
            null);
    }

    private static WebsiteResponseDto MapToDto(Website website, WebsiteLatestStatusDto? latestStatus)
    {
        return new WebsiteResponseDto(
            website.Id,
            website.Name,
            website.Url,
            website.Description,
            website.MonitoringIntervalMinutes,
            website.SlowResponseThresholdMs,
            website.ExpectedStatusPolicy,
            website.IsMonitoringEnabled,
            website.CreatedAt,
            website.UpdatedAt,
            latestStatus);
    }

    private static WebsiteOperationResult<WebsiteResponseDto> Fail(
        WebsiteOperationErrorType errorType,
        string message)
    {
        return new WebsiteOperationResult<WebsiteResponseDto>(false, null, errorType, message);
    }
}
