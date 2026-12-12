
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UptimeGuard.API.Data;

namespace UptimeGuard.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class SslController : ControllerBase
{
    private readonly UptimeGuardDbContext _db;

    public SslController(UptimeGuardDbContext db)
    {
        _db = db;
    }

    // GET: api/Ssl
    // Returns the latest SSL result for each website.
    [HttpGet]
    public async Task<IActionResult> GetLatestChecks(
        CancellationToken cancellationToken)
    {
        var latestChecks = await _db.SslChecks
            .AsNoTracking()
            .Where(s => !_db.SslChecks.Any(other =>
                other.WebsiteId == s.WebsiteId &&
                (
                    other.CheckedAt > s.CheckedAt ||
                    (other.CheckedAt == s.CheckedAt &&
                     other.Id > s.Id)
                )))
            .OrderBy(s => s.Website!.Name)
            .Select(s => new
            {
                s.Id,
                s.WebsiteId,
                WebsiteName = s.Website!.Name,
                WebsiteUrl = s.Website.Url,
                s.CheckedAt,
                s.CertificateExpiryDate,
                s.DaysRemaining,
                s.CertificateStatus,
                s.ErrorMessage
            })
            .ToListAsync(cancellationToken);

        return Ok(latestChecks);
    }

    // GET: api/Ssl/history/1
    // Returns SSL history for a particular website.
    [HttpGet("history/{websiteId:int}")]
    public async Task<IActionResult> GetHistory(
        int websiteId,
        CancellationToken cancellationToken)
    {
        var websiteExists = await _db.Websites
            .AnyAsync(w => w.Id == websiteId, cancellationToken);

        if (!websiteExists)
        {
            return NotFound(new
            {
                message = "Website not found."
            });
        }

        var history = await _db.SslChecks
            .AsNoTracking()
            .Where(s => s.WebsiteId == websiteId)
            .OrderByDescending(s => s.CheckedAt)
            .ThenByDescending(s => s.Id)
            .Take(100)
            .Select(s => new
            {
                s.Id,
                s.WebsiteId,
                s.CheckedAt,
                s.CertificateExpiryDate,
                s.DaysRemaining,
                s.CertificateStatus,
                s.ErrorMessage
            })
            .ToListAsync(cancellationToken);

        return Ok(history);
    }
}
