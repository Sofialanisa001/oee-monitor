using OeeMonitor.Application.Events;

namespace OeeMonitor.Api.Demo;

public sealed class DemoSimulationWorker : BackgroundService
{
    private static readonly TimeSpan TickInterval = TimeSpan.FromSeconds(1);
    private const int SendEveryTicks = 5;
    private static readonly string[] MachineCodes = ["PR-01", "PR-02", "PR-03", "PR-04", "PR-05"];

    private readonly DemoSession _session;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DemoSimulationWorker> _logger;

    public DemoSimulationWorker(DemoSession session, IServiceScopeFactory scopeFactory, ILogger<DemoSimulationWorker> logger)
    {
        _session = session;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TickInterval);
        List<DemoMachine>? machines = null;
        var pending = new List<MachineEventDto>();
        var ticks = 0;

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var now = DateTimeOffset.UtcNow;
            var isActive = _session.GetEndsAt(now) is not null;

            if (!isActive)
            {
                if (machines is not null)
                {

                    // las que quedaron paradas arrancan al cerrar la demo, si no el paro se queda abierto para siempre
                    pending.AddRange(machines.Where(m => !m.IsRunning).Select(m => m.Start(now)));
                    await TrySendAsync(pending, stoppingToken);
                    pending.Clear();
                    machines = null;
                    _logger.LogInformation("Demo terminada");
                }
                continue;
            }

            if (machines is null)
            {
                // demo nueva - máquinas nuevas y todas arrancando
                machines = MachineCodes.Select(code => new DemoMachine(code)).ToList();
                pending.AddRange(machines.Select(m => m.Start(now)));
                ticks = 0;
                _logger.LogInformation("Demo iniciada");
            }

            foreach (var machine in machines)
            {
                pending.AddRange(machine.Tick(now, Random.Shared));
            }

            ticks++;
            if (ticks % SendEveryTicks == 0 && pending.Count > 0)
            {
                if (await TrySendAsync(pending, stoppingToken))
                {
                    pending.Clear();
                }
                else if (pending.Count > EventIngestionService.MaxBatchSize)
                {
                    // si la base no responde un rato, se tiran los más viejos para no pasar de 1000
                    pending.RemoveRange(0, pending.Count - EventIngestionService.MaxBatchSize);
                }
            }
        }
    }

    private async Task<bool> TrySendAsync(List<MachineEventDto> events, CancellationToken ct)
    {
        if (events.Count == 0)
        {
            return true;
        }

        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            // directo al servicio sin HTTP
            var ingestion = scope.ServiceProvider.GetRequiredService<EventIngestionService>();
            var result = await ingestion.IngestAsync(new IngestEventsRequest(events.ToList()), ct);

            _logger.LogInformation("Demo: {Inserted} eventos insertados, {Rejected} rechazados",
                result.Inserted, result.Rejected.Count);
            return true;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Demo: no se pudo guardar el lote, se reintenta en el siguiente envío");
            return false;
        }
    }
}