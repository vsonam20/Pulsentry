
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UptimeGuard.API.Data;

namespace UptimeGuard.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class IncidentsController : ControllerBase
{
    private readonly UptimeGuardDbContext _db;

    public IncidentsController(UptimeGuardDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var incidents = await _db.Incidents
            .AsNoTracking()
            .OrderByDescending(i => i.DetectedAt)
            .Select(i => new
            {
                i.Id,
                i.WebsiteId,
                WebsiteName = i.Website!.Name,
                WebsiteUrl = i.Website!.Url,
                i.IncidentType,
                i.DetectedAt,
                i.RecoveredAt,
                i.DurationSeconds,
                i.Status,
                i.Description
            })
            .ToListAsync(cancellationToken);

        return Ok(incidents);
    }
}
