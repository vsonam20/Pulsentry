
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UptimeGuard.API.Data;

namespace UptimeGuard.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class ComparisonController : ControllerBase
{
    private readonly UptimeGuardDbContext _db;

    public ComparisonController(UptimeGuardDbContext db)
    {
        _db = db;
    }

    // GET: api/Comparison
    // Compares all websites over the same date range.
    [HttpGet]
    public async Task<IActionResult> GetComparison(
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken cancellationToken)
    {
        var endDate = toUtc ?? DateTime.UtcNow;
        var startDate = fromUtc ?? endDate.AddDays(-7);

        if (startDate >= endDate)
        {
            return BadRequest(new
            {
                message = "The start date must be earlier than the end date."
            });
        }

        var websites = await _db.Websites
            .AsNoTracking()
            .OrderBy(w => w.Name)
            .Select(w => new
            {
                w.Id,
                w.Name,
                w.Url,
                w.IsMonitoringEnabled
            })
            .ToListAsync(cancellationToken);

        var checkGroups = await _db.WebsiteChecks
            .AsNoTracking()
            .Where(c =>
                c.CheckedAt >= startDate &&
                c.CheckedAt < endDate)
            .GroupBy(c => c.WebsiteId)
            .Select(group => new
            {
                WebsiteId = group.Key,
                TotalChecks = group.Count(),
                SuccessfulChecks = group.Count(c => c.IsAvailable),
                FailedChecks = group.Count(c => !c.IsAvailable),
                SlowChecks = group.Count(c => c.IsSlow),
                AverageResponseTimeMs = group.Average(c =>
                    (double?)c.ResponseTimeMs)
            })
            .ToListAsync(cancellationToken);

        var checkLookup = checkGroups.ToDictionary(
            group => group.WebsiteId);

        var comparison = websites.Select(website =>
        {
            checkLookup.TryGetValue(
                website.Id,
                out var stats);

            var totalChecks = stats?.TotalChecks ?? 0;
            var successfulChecks = stats?.SuccessfulChecks ?? 0;

            double? uptimePercentage = totalChecks == 0
                ? null
                : Math.Round(
                    successfulChecks * 100.0 / totalChecks,
                    2);

            return new
            {
                website.Id,
                website.Name,
                website.Url,
                website.IsMonitoringEnabled,

                TotalChecks = totalChecks,
                SuccessfulChecks = successfulChecks,
                FailedChecks = stats?.FailedChecks ?? 0,
                SlowChecks = stats?.SlowChecks ?? 0,

                UptimePercentage = uptimePercentage,

                AverageResponseTimeMs =
                    stats?.AverageResponseTimeMs is double average
                        ? Math.Round(average, 2)
                        : (double?)null
            };
        }).ToList();

        return Ok(new
        {
            FromUtc = startDate,
            ToUtc = endDate,
            TotalWebsites = websites.Count,
            Comparison = comparison
        });
    }
}

