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
            return BadRequest("The batch must contain at least one event.");
        }

        if (request.Events.Count > EventIngestionService.MaxBatchSize)
        {
            return BadRequest($"The batch cannot contain more than {EventIngestionService.MaxBatchSize} events.");
        }

        var result = await _ingestion.IngestAsync(request, cancellationToken);
        return Ok(result);
    }
}