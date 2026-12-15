using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using OeeMonitor.Application.Auth;
using OeeMonitor.Infrastructure.Auth;

namespace OeeMonitor.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AccessToken>> Login(LoginRequest request, CancellationToken ct)
    {
        var token = await _auth.LoginAsync(request, DateTimeOffset.UtcNow, ct);

        if (token is null)
        {
            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Credenciales inválidas",
                detail: "Usuario o contraseña incorrectos.");
        }

        return Ok(token);
    }

    // para probar que el token funciona
    [Authorize]
    [HttpGet("me")]
    public object Me() => new
    {
        Id = User.FindFirst("sub")?.Value,
        Username = User.Identity?.Name,
        Role = User.FindFirst(JwtTokenIssuer.RoleClaimType)?.Value
    };
}