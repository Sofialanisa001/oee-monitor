using Microsoft.AspNetCore.Mvc;

using OeeMonitor.Application.Events;

namespace OeeMonitor.Api.Controllers;

[ApiController]
[Route("api/events")]
public sealed class EventsController : ControllerBase
{
    private readonly EventIngestionService _ingestion;

    public EventsController(EventIngestionService ingestion)
    {
        _ingestion = ingestion;
    }

    [HttpPost("batch")]
    public async Task<ActionResult<IngestEventsResult>> IngestBatch(
        IngestEventsRequest request, CancellationToken cancellationToken)
    {
        if (request.Events is null || request.Events.Count == 0)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Lote inválido",
                detail: "El lote debe contener al menos un evento.");
        }

        if (request.Events.Count > EventIngestionService.MaxBatchSize)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Lote inválido",
                detail: $"El lote no puede contener más de {EventIngestionService.MaxBatchSize} eventos.");
        }

        var result = await _ingestion.IngestAsync(request, cancellationToken);
        return Ok(result);
    }
}