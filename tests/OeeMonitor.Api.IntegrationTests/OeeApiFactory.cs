using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using OeeMonitor.Api.BackgroundServices;
using OeeMonitor.Api.Demo;
using OeeMonitor.Infrastructure.Persistence;

using Testcontainers.PostgreSql;

namespace OeeMonitor.Api.IntegrationTests;

public sealed class OeeApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string TestSigningKey = "llave-solo-para-pruebas-de-integracion-0123456789";

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<OeeDbContext>();
        await db.Database.MigrateAsync();
    }

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Oee", _postgres.GetConnectionString());
        builder.UseSetting("Jwt:SigningKey", TestSigningKey);

        builder.ConfigureServices(services =>
        {
            services.RemoveHostedService<DowntimeDerivationWorker>();
            services.RemoveHostedService<DemoSimulationWorker>();
        });
    }

    public async Task SeedAsync(Func<OeeDbContext, Task> seed)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<OeeDbContext>();
        await seed(db);
        await db.SaveChangesAsync();
    }
}

internal static class ServiceCollectionTestExtensions
{
    public static void RemoveHostedService<T>(this IServiceCollection services) where T : IHostedService
    {
        var descriptor = services.Single(d =>
            d.ServiceType == typeof(IHostedService) && d.ImplementationType == typeof(T));
        services.Remove(descriptor);
    }
}

[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<OeeApiFactory>
{
    public const string Name = "api";
}
