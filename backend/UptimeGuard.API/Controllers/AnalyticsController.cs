
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UptimeGuard.API.Data;

namespace UptimeGuard.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class AnalyticsController : ControllerBase
{
    private readonly UptimeGuardDbContext _db;

    public AnalyticsController(UptimeGuardDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAnalytics(
        [FromQuery] DateTime? fromUtc,
        [FromQuery] DateTime? toUtc,
        [FromQuery] int? websiteId,
        CancellationToken cancellationToken)
    {
        var end = toUtc.HasValue
            ? NormalizeUtc(toUtc.Value)
            : DateTime.UtcNow;

        var start = fromUtc.HasValue
            ? NormalizeUtc(fromUtc.Value)
            : end.AddDays(-7);

        if (start >= end)
        {
            return BadRequest(new
            {
                error = "The start date must be earlier than the end date."
            });
        }

        if (websiteId.HasValue && websiteId.Value <= 0)
        {
            return BadRequest(new
            {
                error = "Website ID must be greater than zero."
            });
        }

        var query = _db.WebsiteChecks
            .AsNoTracking()
            .Where(c => c.CheckedAt >= start && c.CheckedAt < end);

        if (websiteId.HasValue)
        {
            query = query.Where(c => c.WebsiteId == websiteId.Value);
        }

        var totalChecks = await query.CountAsync(cancellationToken);

        var successfulChecks = await query.CountAsync(
            c => c.IsAvailable, cancellationToken);

        var failedChecks = totalChecks - successfulChecks;

        var slowChecks = await query.CountAsync(
            c => c.IsSlow, cancellationToken);

        var averageResponseTime = totalChecks == 0
            ? 0
            : await query.AverageAsync(
                c => (double)c.ResponseTimeMs, cancellationToken);

        var uptimePercentage = totalChecks == 0
            ? (double?)null
            : Math.Round(
                successfulChecks * 100.0 / totalChecks, 2);


        var dailyTrend = await query
            .GroupBy(c => c.CheckedAt.Date)
            .Select(g => new
            {
                Date = g.Key,
                TotalChecks = g.Count(),
                SuccessfulChecks = g.Count(c => c.IsAvailable),
                FailedChecks = g.Count(c => !c.IsAvailable),
                SlowChecks = g.Count(c => c.IsSlow),
                AverageResponseTimeMs = g.Average(
                    c => (double)c.ResponseTimeMs)
            })
            .OrderBy(d => d.Date)
            .ToListAsync(cancellationToken);


        var websiteBreakdown = await query
            .GroupBy(c => new
            {
                c.WebsiteId,
                WebsiteName = c.Website!.Name
            })
            .Select(g => new
            {
                WebsiteId = g.Key.WebsiteId,
                WebsiteName = g.Key.WebsiteName,
                TotalChecks = g.Count(),
                SuccessfulChecks = g.Count(c => c.IsAvailable),
                FailedChecks = g.Count(c => !c.IsAvailable),
                SlowChecks = g.Count(c => c.IsSlow),
                UptimePercentage = Math.Round(
                    g.Count(c => c.IsAvailable) * 100.0 / g.Count(), 2),
                AverageResponseTimeMs = g.Average(
                    c => (double)c.ResponseTimeMs)
            })
            .OrderBy(w => w.WebsiteName)
            .ToListAsync(cancellationToken);

        return Ok(new
        {
            FromUtc = start,
            ToUtc = end,
            TotalChecks = totalChecks,
            SuccessfulChecks = successfulChecks,
            FailedChecks = failedChecks,
            SlowChecks = slowChecks,
            UptimePercentage = uptimePercentage,
            AverageResponseTimeMs = Math.Round(averageResponseTime, 2),
            DailyTrend = dailyTrend,
            WebsiteBreakdown = websiteBreakdown
        });
    }

    private static DateTime NormalizeUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}
