using Microsoft.AspNetCore.Mvc;
using TowerFight.API.Models;
using TowerFight.BusinessLogic.Services;
using TowerFight.BusinessLogic.Models;
using Microsoft.AspNetCore.Authorization;
using TowerFight.API.Bootstrap;

namespace TowerFight.API.Controllers;

/// <summary>Processes Banzai log entries.</summary>
[ApiController]
[Route("api/banzai-log")]
public sealed class BanzaiLogController(
    IBanzaiLogService banzaiLogService,
    ILogger<BanzaiLogController> logger) : Controller
{
    /// <summary>Returns log entries grouped by game run and normalized event text.</summary>
    [Authorize(Policies.Admin)]
    [HttpGet(Name = "GetGroupedBanzaiLogs")]
    [ProducesResponseType(typeof(IReadOnlyList<BanzaiRun>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BanzaiRun>>> GetGroupedAsync(CancellationToken cancellationToken)
    {
        var runs = await banzaiLogService.GetGroupedAsync(cancellationToken);
        return Ok(runs);
    }

    /// <summary>Displays a chart of Banzai run event counts.</summary>
    [Authorize(Policies.Admin)]
    [HttpGet("diagram", Name = "GetBanzaiLogDiagram")]
    [Produces("text/html")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetDiagram() => View("Diagram");

    /// <summary>Inserts a Banzai log entry.</summary>
    [HttpPost(Name = "InsertBanzaiLog")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> InsertAsync(
        [FromBody] InsertBanzaiLogRequest request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Received Banzai log request for {Guid} with {EntryLength} characters.",
            request.Guid,
            request.Entry.Length);

        await banzaiLogService.InsertAsync(request.Guid, request.Entry, cancellationToken);

        logger.LogInformation("Banzai log request for {Guid} completed successfully.", request.Guid);
        return Ok();
    }
}
