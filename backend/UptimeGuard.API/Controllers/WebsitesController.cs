using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UptimeGuard.API.DTOs;
using UptimeGuard.API.Interfaces;

namespace UptimeGuard.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class WebsitesController : ControllerBase
{
    private readonly IWebsiteService _websiteService;

    public WebsitesController(IWebsiteService websiteService)
    {
        _websiteService = websiteService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<WebsiteResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WebsiteResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var websites = await _websiteService.GetAllAsync(cancellationToken);
        return Ok(websites);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(WebsiteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WebsiteResponseDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var website = await _websiteService.GetByIdAsync(id, cancellationToken);
        return website is null ? NotFound(new { error = "Monitored website not found." }) : Ok(website);
    }

    [HttpPost]
    [ProducesResponseType(typeof(WebsiteResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WebsiteResponseDto>> Create(
        [FromBody] CreateWebsiteRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _websiteService.CreateAsync(request, cancellationToken);
        if (!result.Succeeded || result.Data is null)
        {
            return MapError(result.ErrorType, result.ErrorMessage);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Data.Id }, result.Data);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(WebsiteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WebsiteResponseDto>> Update(
        int id,
        [FromBody] UpdateWebsiteRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _websiteService.UpdateAsync(id, request, cancellationToken);
        if (!result.Succeeded || result.Data is null)
        {
            return MapError(result.ErrorType, result.ErrorMessage);
        }

        return Ok(result.Data);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _websiteService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound(new { error = "Monitored website not found." });
    }

    [HttpPatch("{id:int}/monitoring")]
    [ProducesResponseType(typeof(WebsiteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WebsiteResponseDto>> ToggleMonitoring(
        int id,
        [FromBody] ToggleMonitoringRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _websiteService.SetMonitoringEnabledAsync(id, request.IsMonitoringEnabled, cancellationToken);
        if (!result.Succeeded || result.Data is null)
        {
            return MapError(result.ErrorType, result.ErrorMessage);
        }

        return Ok(result.Data);
    }

    private ActionResult MapError(WebsiteOperationErrorType errorType, string? message)
    {
        var payload = new { error = message ?? "Operation failed." };
        return errorType switch
        {
            WebsiteOperationErrorType.NotFound => NotFound(payload),
            WebsiteOperationErrorType.Conflict => Conflict(payload),
            _ => BadRequest(payload)
        };
    }
}
