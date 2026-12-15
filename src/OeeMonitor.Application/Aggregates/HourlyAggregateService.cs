using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OeeMonitor.Domain.Aggregates;
using OeeMonitor.Domain.Entities;
using OeeMonitor.Domain.Shifts;

namespace OeeMonitor.Application.Aggregates;

public sealed class HourlyAggregationService
{
    public const int HoursToRecalculate = 3;  // los eventos pueden llegar tarde (reintentos)
    public const int StartupHoursToRecalculate = 24;  // al arrancar, para tapar el hueco mientras la app estaba dormida
    private readonly IHourlyAggregateStore _store;
    private readonly ILogger<HourlyAggregationService> _logger;
    private readonly TimeZoneInfo _plantTimeZone;

    public HourlyAggregationService(
        IHourlyAggregateStore store,
        IOptions<PlantOptions> plantOptions,
        ILogger<HourlyAggregationService> logger)
    {
        _store = store;
        _logger = logger;
        _plantTimeZone = TimeZoneInfo.FindSystemTimeZoneById(plantOptions.Value.TimeZone);
    }

    public async Task RunAsync(DateTimeOffset now, int hoursToRecalculate, CancellationToken ct)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(hoursToRecalculate, 1);
        now = now.ToUniversalTime();
        var currentHour = new DateTimeOffset(now.Year, now.Month, now.Day, now.Hour, 0, 0, TimeSpan.Zero);
        var from = currentHour.AddHours(-(hoursToRecalculate - 1));
        var to = currentHour.AddHours(1);

        var shifts = await _store.GetActiveShiftsAsync(ct);
        var breaks = await _store.GetBreaksAsync(ct);
        var machineIds = await _store.GetActiveMachineIdsAsync(ct);

        foreach (var machineId in machineIds)
        {
            try
            {
                await AggregateMachineAsync(machineId, from, to, now, shifts, breaks, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _store.DiscardChanges();
                _logger.LogError(ex, "No se pudieron calcular los agregados de la máquina {MachineId}", machineId);
            }
        }
    }

    private async Task AggregateMachineAsync(
        int machineId,
        DateTimeOffset from,
        DateTimeOffset to,
        DateTimeOffset now,
        IReadOnlyList<Shift> shifts,
        IReadOnlyList<ShiftBreak> breaks,
        CancellationToken ct)
    {
        var downtimes = await _store.GetDowntimesAsync(machineId, from, to, ct);
        var existing = (await _store.GetAggregatesAsync(machineId, from, to, ct))
            .ToDictionary(a => a.HourStart);

        for (var hour = from; hour < to; hour = hour.AddHours(1))
        {
            var time = HourlyAggregator.Compute(hour, now, _plantTimeZone, shifts, breaks, downtimes);
            var (total, bad) = await _store.GetCountsAsync(machineId, hour, hour.AddHours(1), ct);
            // el turno se toma del inicio de la hora
            var slot = ShiftCalendar.Resolve(shifts, TimeZoneInfo.ConvertTime(hour, _plantTimeZone).DateTime);

            // si ya existe la hora se actualiza si no se crea
            if (!existing.TryGetValue(hour, out var aggregate))
            {
                aggregate = new HourlyAggregate { MachineId = machineId, HourStart = hour };
                _store.Add(aggregate);
            }

            aggregate.ShiftId = slot?.Shift.Id;
            aggregate.ShiftDate = slot?.ShiftDate;
            aggregate.PlannedSec = time.PlannedSec;
            aggregate.DowntimeSec = time.DowntimeSec;
            aggregate.TotalCount = total;
            aggregate.BadCount = bad;
            aggregate.CalculatedAt = now;
        }

        await _store.SaveChangesAsync(ct);
    }
}