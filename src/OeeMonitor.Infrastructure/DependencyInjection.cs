using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OeeMonitor.Infrastructure.Persistence;
using OeeMonitor.Application.Events;

namespace OeeMonitor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Oee") ?? throw new InvalidOperationException("Falta la cadena de conexión 'Oee'. En desarrollo, configúrala con dotnet user-secrets.");
       
        services.AddDbContext<OeeDbContext>(options =>
            options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());

        services.AddScoped<IEventIngestionStore, EventIngestionStore>();

        return services;
    }
}