using Microsoft.Extensions.Options;

using OeeMonitor.Application.Aggregates;
using OeeMonitor.Domain.Aggregates;

namespace OeeMonitor.Application.Reports;

// OEE de los últimos minutos, calculado al momento desde los eventos.
// el reporte del día diluye 10 min de demo entre todas las horas del turno; este no
public sealed class LiveOeeService
{
    public const int MaxMinutes = 60;

    private readonly IReportStore _reports;
    private readonly IHourlyAggregateStore _store;
    private readonly TimeZoneInfo _plantTimeZone;

    public LiveOeeService(IReportStore reports, IHourlyAggregateStore store, IOptions<PlantOptions> plantOptions)
    {
        _reports = reports;
        _store = store;
        _plantTimeZone = TimeZoneInfo.FindSystemTimeZoneById(plantOptions.Value.TimeZone);
    }

    public async Task<IReadOnlyList<OeeReport>> GetAsync(int minutes, DateTimeOffset now, CancellationToken ct)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(minutes, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minutes, MaxMinutes);

        var start = now.AddMinutes(-minutes);
        var shifts = await _store.GetActiveShiftsAsync(ct);
        var breaks = await _store.GetBreaksAsync(ct);
        var machines = await _reports.GetActiveMachinesAsync(ct);

        var result = new List<OeeReport>();
        foreach (var machine in machines)
        {
            var downtimes = await _store.GetDowntimesAsync(machine.Id, start, now, ct);
            // HourlyAggregator acepta cualquier inicio, no solo horas exactas, mientras el rango sea de una hora o menos
            var time = HourlyAggregator.Compute(start, now, _plantTimeZone, shifts, breaks, downtimes);
            var (total, bad) = await _store.GetCountsAsync(machine.Id, start, now, ct);

            result.Add(ReportService.ToReport(new OeeTotals(
                machine.Code, null, machine.IdealCycleSec, time.PlannedSec, time.DowntimeSec, total, bad)));
        }

        return result;
    }
}
