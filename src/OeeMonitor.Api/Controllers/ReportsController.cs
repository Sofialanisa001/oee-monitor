using Microsoft.AspNetCore.Mvc;
using OeeMonitor.Application.Reports;

namespace OeeMonitor.Api.Controllers;

[ApiController]
[Route("api/reports")]
public sealed class ReportsController : ControllerBase
{
    private readonly ReportService _reports;

    public ReportsController(ReportService reports)
    {
        _reports = reports;
    }

    // GET api/reports/oee/daily?date=2026-12-13
    [HttpGet("oee/daily")]
    public async Task<ActionResult<IReadOnlyList<OeeReport>>> GetDailyOee(
        [FromQuery] DateOnly date, CancellationToken cancellationToken)
        => Ok(await _reports.GetDailyOeeAsync(date, cancellationToken));

    // GET api/reports/oee/live?minutes=15
    [HttpGet("oee/live")]
    public async Task<ActionResult<IReadOnlyList<OeeReport>>> GetLiveOee(
        [FromServices] LiveOeeService live, [FromQuery] int minutes = 15, CancellationToken cancellationToken = default)
    {
        if (minutes < 1 || minutes > LiveOeeService.MaxMinutes)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Ventana inválida",
                detail: $"minutes debe estar entre 1 y {LiveOeeService.MaxMinutes}.");
        }

        return Ok(await live.GetAsync(minutes, DateTimeOffset.UtcNow, cancellationToken));
    }

    // GET api/reports/oee/shifts?date=2026-12-13
    [HttpGet("oee/shifts")]
    public async Task<ActionResult<IReadOnlyList<OeeReport>>> GetShiftOee(
        [FromQuery] DateOnly date, CancellationToken cancellationToken)
        => Ok(await _reports.GetShiftOeeAsync(date, cancellationToken));

    // GET api/reports/downtimes/pareto?from=2026-12-13&to=2026-12-13
    [HttpGet("downtimes/pareto")]
    public async Task<ActionResult<IReadOnlyList<ParetoItem>>> GetDowntimePareto(
        [FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken cancellationToken)
    {
        if (to < from)
        {
            return BadRequest("'to' no puede ser anterior a 'from'.");
        }

        return Ok(await _reports.GetDowntimeParetoAsync(from, to, DateTimeOffset.UtcNow, cancellationToken));
    }
}