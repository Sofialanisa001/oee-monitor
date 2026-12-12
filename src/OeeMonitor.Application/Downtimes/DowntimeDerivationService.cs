using Microsoft.Extensions.Logging;
using OeeMonitor.Domain.Downtimes;
using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Application.Downtimes;

public sealed class DowntimeDerivationService
{
    public static readonly TimeSpan Lookback = TimeSpan.FromHours(24);
    private readonly IDowntimeStore _store;
    private readonly ILogger<DowntimeDerivationService> _logger;

    public DowntimeDerivationService(IDowntimeStore store, ILogger<DowntimeDerivationService> logger)
    {
        _store = store;
        _logger = logger;
    }

    public async Task RunAsync(DateTimeOffset now, CancellationToken ct)
    {
        var machines = await _store.GetMachinesAsync(ct);

        foreach (var machine in machines)
        {
            try
            {
                await DeriveForMachineAsync(machine, now, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _store.DiscardChanges();
                _logger.LogError(ex, "No se pudieron derivar los paros de la máquina {MachineId}", machine.MachineId);
            }
        }
    }

    private async Task DeriveForMachineAsync(MachineThreshold machine, DateTimeOffset now, CancellationToken ct)
    {
        var windowStart = now - Lookback;
        var existing = await _store.GetDowntimesAsync(machine.MachineId, windowStart, ct);

        var from = existing
            .Where(d => d.EndedAt == null)
            .Select(d => d.StartedAt)
            .Append(windowStart)
            .Min();

        var events = await _store.GetStateEventsAsync(machine.MachineId, from, ct);
        var derived = DowntimeDeriver.Derive(events, machine.MinorStopThreshold, now);

        var existingByStart = existing.ToDictionary(d => d.StartedAt);

        foreach (var interval in derived)
        {
            if (existingByStart.Remove(interval.StartedAt, out var current))
            {
                if (current.EndedAt != interval.EndedAt)
                {
                    current.EndedAt = interval.EndedAt;
                }
            }
            else
            {
                _store.Add(new Downtime
                {
                    MachineId = machine.MachineId,
                    StartedAt = interval.StartedAt,
                    EndedAt = interval.EndedAt
                });
            }
        }

        foreach (var stale in existingByStart.Values)
        {
            if (stale.ReasonId is null)
            {
                _store.Remove(stale);
            }
            else
            {
                _logger.LogWarning(
                    "El paro {DowntimeId} de la máquina {MachineId} (desde {StartedAt}) está clasificado pero ya no aparece en los eventos. No se borró.",
                    stale.Id, machine.MachineId, stale.StartedAt);
            }
        }

        await _store.SaveChangesAsync(ct);
    }
}