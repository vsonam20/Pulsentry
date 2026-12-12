
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UptimeGuard.API.Data;

namespace UptimeGuard.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class CalendarController : ControllerBase
{
    private readonly UptimeGuardDbContext _db;

    public CalendarController(UptimeGuardDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetCalendar(
        [FromQuery] int year,
        [FromQuery] int month,
        [FromQuery] int? websiteId,
        CancellationToken cancellationToken)
    {
        if (year < 2000 || year > 2100 || month < 1 || month > 12)
        {
            return BadRequest(new
            {
                error = "Please provide a valid year and month."
            });
        }

        if (websiteId.HasValue && websiteId.Value <= 0)
        {
            return BadRequest(new
            {
                error = "Website ID must be greater than zero."
            });
        }

        var start = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(1);

        var query = _db.WebsiteChecks
            .AsNoTracking()
            .Where(c => c.CheckedAt >= start && c.CheckedAt < end);

        if (websiteId.HasValue)
        {
            query = query.Where(c => c.WebsiteId == websiteId.Value);
        }

        var dailyData = await query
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

        var websites = await _db.Websites
            .AsNoTracking()
            .OrderBy(w => w.Name)
            .Select(w => new
            {
                w.Id,
                w.Name
            })
            .ToListAsync(cancellationToken);

        var days = dailyData.Select(d => new
        {
            Date = d.Date.ToString("yyyy-MM-dd"),
            d.TotalChecks,
            d.SuccessfulChecks,
            d.FailedChecks,
            d.SlowChecks,
            UptimePercentage = Math.Round(
                d.SuccessfulChecks * 100.0 / d.TotalChecks, 2),
            AverageResponseTimeMs = Math.Round(
                d.AverageResponseTimeMs, 2)
        });

        return Ok(new
        {
            Year = year,
            Month = month,
            FromUtc = start,
            ToUtc = end,
            Websites = websites,
            Days = days
        });
    }

    [HttpGet("day")]
    public async Task<IActionResult> GetDayDetails(
        [FromQuery] DateTime date,
        [FromQuery] int? websiteId,
        CancellationToken cancellationToken)
    {
        var day = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
        var nextDay = day.AddDays(1);

        if (websiteId.HasValue && websiteId.Value <= 0)
        {
            return BadRequest(new
            {
                error = "Website ID must be greater than zero."
            });
        }

        var query = _db.WebsiteChecks
            .AsNoTracking()
            .Where(c => c.CheckedAt >= day && c.CheckedAt < nextDay);

        if (websiteId.HasValue)
        {
            query = query.Where(c => c.WebsiteId == websiteId.Value);
        }

        var checks = await query
            .OrderByDescending(c => c.CheckedAt)
            .Select(c => new
            {
                c.Id,
                c.WebsiteId,
                WebsiteName = c.Website!.Name,
                c.CheckedAt,
                c.HttpStatusCode,
                c.ResponseTimeMs,
                c.IsAvailable,
                c.IsSlow,
                c.ErrorMessage
            })
            .ToListAsync(cancellationToken);

        return Ok(new
        {
            Date = day.ToString("yyyy-MM-dd"),
            TotalChecks = checks.Count,
            SuccessfulChecks = checks.Count(c => c.IsAvailable),
            FailedChecks = checks.Count(c => !c.IsAvailable),
            Checks = checks
        });
    }
}
