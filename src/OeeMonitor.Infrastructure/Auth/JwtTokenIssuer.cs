using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

using OeeMonitor.Application.Auth;
using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Infrastructure.Auth;

public sealed class JwtTokenIssuer : ITokenIssuer
{
    public const string NameClaimType = "name";
    public const string RoleClaimType = "role";

    private readonly JwtOptions _options;
    private readonly JsonWebTokenHandler _handler = new();

    public JwtTokenIssuer(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public AccessToken Issue(User user, DateTimeOffset now)
    {
        var expiresAt = now.AddMinutes(_options.ExpiresMinutes);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expiresAt.UtcDateTime,
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = user.Id.ToString(),
                [NameClaimType] = user.Username,
                [RoleClaimType] = user.Role.ToString()
            },
            SigningCredentials = new SigningCredentials(
                CreateSigningKey(_options.SigningKey),
                SecurityAlgorithms.HmacSha256)
        };

        return new AccessToken(_handler.CreateToken(descriptor), expiresAt);
    }

    public static SymmetricSecurityKey CreateSigningKey(string signingKey)
        => new(Encoding.UTF8.GetBytes(signingKey));
}