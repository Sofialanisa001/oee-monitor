using System.Text.Json.Serialization;
using System.Text;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using OeeMonitor.Application;
using OeeMonitor.Infrastructure;
using OeeMonitor.Api.BackgroundServices;
using OeeMonitor.Api.Demo;
using OeeMonitor.Infrastructure.Auth;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddOptions<PlantOptions>()
    .Bind(builder.Configuration.GetSection(PlantOptions.SectionName))
    .Validate(o => TimeZoneInfo.TryFindSystemTimeZoneById(o.TimeZone, out _),
              "Plant:TimeZone no es una zona horaria válida.")
    .ValidateOnStart();

builder.Services.AddSingleton<DemoSession>();
builder.Services.AddHostedService<DemoSimulationWorker>();

builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer) && !string.IsNullOrWhiteSpace(o.Audience),
              "Jwt:Issuer y Jwt:Audience son obligatorios.")
    .Validate(o => Encoding.UTF8.GetByteCount(o.SigningKey) >= 32,
              "Jwt:SigningKey debe tener al menos 32 bytes. En desarrollo, configúrala con dotnet user-secrets.")
    .Validate(o => o.ExpiresMinutes > 0, "Jwt:ExpiresMinutes debe ser mayor a 0.")
    .ValidateOnStart();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearer, jwtOptions) =>
    {
        var jwt = jwtOptions.Value;
        bearer.MapInboundClaims = false;
        bearer.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = JwtTokenIssuer.CreateSigningKey(jwt.SigningKey),
            NameClaimType = JwtTokenIssuer.NameClaimType,
            RoleClaimType = JwtTokenIssuer.RoleClaimType,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddHostedService<DowntimeDerivationWorker>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// Expone Program para WebApplicationFactory en las pruebas de integración.
public partial class Program;
