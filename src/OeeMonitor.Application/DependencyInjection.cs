using Microsoft.Extensions.DependencyInjection;

using OeeMonitor.Application.Downtimes;
using OeeMonitor.Application.Events;
using OeeMonitor.Application.Aggregates;

namespace OeeMonitor.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<EventIngestionService>();
        services.AddScoped<DowntimeDerivationService>();
        services.AddScoped<HourlyAggregationService>();
        return services;
    }
}