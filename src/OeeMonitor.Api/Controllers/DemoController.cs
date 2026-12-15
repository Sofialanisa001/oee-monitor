using Microsoft.AspNetCore.Mvc;

using OeeMonitor.Api.Demo;

namespace OeeMonitor.Api.Controllers;

[ApiController]
[Route("api/demo")]
public sealed class DemoController : ControllerBase
{
    private readonly DemoSession _session;

    public DemoController(DemoSession session)
    {
        _session = session;
    }

    [HttpPost("start")]
    public IActionResult Start()
    {
        var now = DateTimeOffset.UtcNow;

        if (!_session.TryStart(now, out var endsAt))
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "La demo ya está corriendo",
                detail: $"Termina a las {endsAt:O} (UTC).");
        }

        return Accepted(new DemoStatus(true, endsAt));  // 202 la demo sigue corriendo después de responder
    }

    [HttpGet]
    public DemoStatus Get()
    {
        var endsAt = _session.GetEndsAt(DateTimeOffset.UtcNow);
        return new DemoStatus(endsAt is not null, endsAt);
    }
}

public sealed record DemoStatus(bool IsRunning, DateTimeOffset? EndsAt);