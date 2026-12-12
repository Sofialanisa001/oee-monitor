using OeeMonitor.Application.Downtimes;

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

        do
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var service = scope.ServiceProvider.GetRequiredService<DowntimeDerivationService>();
                await service.RunAsync(DateTimeOffset.UtcNow, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Falló una vuelta de la derivación de paros");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}