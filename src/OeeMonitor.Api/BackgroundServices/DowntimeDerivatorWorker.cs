using OeeMonitor.Application.Downtimes;
using OeeMonitor.Application.Aggregates;

namespace OeeMonitor.Api.BackgroundServices;

public sealed class DowntimeDerivationWorker : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(30);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DowntimeDerivationWorker> _logger;

    public DowntimeDerivationWorker(IServiceScopeFactory scopeFactory, ILogger<DowntimeDerivationWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        var isFirstTick = true;

        do
        {
            try
            {
                var now = DateTimeOffset.UtcNow;
                // el worker es singleton y los servicios son scoped
                await using (var scope = _scopeFactory.CreateAsyncScope())
                {
                    var downtimes = scope.ServiceProvider.GetRequiredService<DowntimeDerivationService>();
                    await downtimes.RunAsync(now, stoppingToken);
                }

                await using (var scope = _scopeFactory.CreateAsyncScope())
                {
                    var aggregates = scope.ServiceProvider.GetRequiredService<HourlyAggregationService>();
                    var hours = isFirstTick
                        ? HourlyAggregationService.StartupHoursToRecalculate
                        : HourlyAggregationService.HoursToRecalculate;

                    await aggregates.RunAsync(now, hours, stoppingToken);
                }

                // si falló la siguiente vuelta vuelve a intentar las 24 h
                isFirstTick = false;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Falló una vuelta de la derivación de paros");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}