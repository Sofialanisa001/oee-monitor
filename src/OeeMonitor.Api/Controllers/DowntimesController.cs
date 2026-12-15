using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using OeeMonitor.Application.Downtimes;
using OeeMonitor.Domain.Enums;
using OeeMonitor.Infrastructure.Auth;

namespace OeeMonitor.Api.Controllers;

[ApiController]
[Route("api/downtimes")]
public sealed class DowntimesController : ControllerBase
{
    private const string CanClassify = nameof(UserRole.Operator) + "," + nameof(UserRole.Supervisor);

    private readonly DowntimeClassificationService _classification;

    public DowntimesController(DowntimeClassificationService classification)
    {
        _classification = classification;
    }

    // GET api/downtimes?date=2026-12-15&unclassifiedOnly=true
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DowntimeItem>>> List(
        [FromQuery] DateOnly date, [FromQuery] bool unclassifiedOnly, CancellationToken ct)
        => Ok(await _classification.ListAsync(date, unclassifiedOnly, ct));

    // GET api/downtimes/reasons  (para llenar el select del front)
    [HttpGet("reasons")]
    public async Task<ActionResult<IReadOnlyList<ReasonItem>>> Reasons(CancellationToken ct)
        => Ok(await _classification.ListReasonsAsync(ct));

    // PATCH api/downtimes/15/reason   { "reasonCode": "AVR-MEC" }
    [Authorize(Roles = CanClassify)]
    [HttpPatch("{id:long}/reason")]
    public async Task<IActionResult> Classify(long id, ClassifyDowntimeRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.ReasonCode))
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Causa requerida",
                detail: "Envía el código de la causa, por ejemplo \"AVR-MEC\".");
        }

        // si llegó aquí el token ya se validó
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        var role = Enum.Parse<UserRole>(User.FindFirst(JwtTokenIssuer.RoleClaimType)!.Value);

        var outcome = await _classification.ClassifyAsync(
            id, request.ReasonCode, userId, role, DateTimeOffset.UtcNow, ct);

        return outcome switch
        {
            ClassifyOutcome.Classified => NoContent(),
            ClassifyOutcome.DowntimeNotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Paro no encontrado",
                detail: $"No existe un paro con id {id}."),
            ClassifyOutcome.UnknownReason => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Causa desconocida",
                detail: $"No existe una causa activa con código '{request.ReasonCode}'."),
            ClassifyOutcome.AlreadyClassified => Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "El paro ya está clasificado",
                detail: "Solo un supervisor puede cambiar una clasificación."),
            ClassifyOutcome.Conflict => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "El paro cambió",
                detail: "Alguien más modificó este paro mientras lo clasificabas. Vuelve a cargarlo e intenta de nuevo."),
            _ => throw new InvalidOperationException($"Resultado no manejado: {outcome}")
        };
    }
}
