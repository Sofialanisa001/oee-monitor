using Microsoft.Extensions.DependencyInjection;

using OeeMonitor.Application.Events;

namespace OeeMonitor.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {   
        services.AddScoped<EventIngestionService>();
        return services;
    }
}