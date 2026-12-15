using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using OeeMonitor.Application.Downtimes;
using OeeMonitor.Application.Events;
using OeeMonitor.Application.Aggregates;
using OeeMonitor.Application.Reports;
using OeeMonitor.Application.Auth;
using OeeMonitor.Infrastructure.Persistence;
using OeeMonitor.Infrastructure.Auth;

namespace OeeMonitor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Oee") ?? throw new InvalidOperationException("Falta la cadena de conexión 'Oee'. En desarrollo, configúrala con dotnet user-secrets.");

        services.AddDbContext<OeeDbContext>(options =>
            options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());

        services.AddHealthChecks().AddDbContextCheck<OeeDbContext>("postgres"); 

        services.AddScoped<IEventIngestionStore, EventIngestionStore>();
        services.AddScoped<IDowntimeStore, DowntimeStore>();
        services.AddScoped<IReportStore, ReportStore>();
        services.AddScoped<IHourlyAggregateStore, HourlyAggregateStore>();

        services.AddScoped<IUserStore, UserStore>();
        services.AddScoped<IDowntimeClassificationStore, DowntimeClassificationStore>();

        // no guardan estado ni usan el DbContext
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ITokenIssuer, JwtTokenIssuer>();

        return services;
    }
}