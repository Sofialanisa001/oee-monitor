using Microsoft.Extensions.DependencyInjection;

using OeeMonitor.Application.Downtimes;
using OeeMonitor.Application.Events;
using OeeMonitor.Application.Aggregates;
using OeeMonitor.Application.Reports;
using OeeMonitor.Application.Auth;

namespace OeeMonitor.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<EventIngestionService>();
        services.AddScoped<DowntimeDerivationService>();
        services.AddScoped<HourlyAggregationService>();
        services.AddScoped<ReportService>();
        services.AddScoped<LiveOeeService>();
        services.AddScoped<AuthService>();
        services.AddScoped<DowntimeClassificationService>();
        return services;
    }
}