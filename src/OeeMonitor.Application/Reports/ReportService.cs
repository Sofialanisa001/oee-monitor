using Microsoft.Extensions.Options;
using OeeMonitor.Domain.Oee;

namespace OeeMonitor.Application.Reports;

public sealed class ReportService
{
    public const string UnclassifiedReason = "Sin clasificar";

    private readonly IReportStore _store;
    private readonly TimeZoneInfo _plantTimeZone;

    public ReportService(IReportStore store, IOptions<PlantOptions> plantOptions)
    {
        _store = store;
        _plantTimeZone = TimeZoneInfo.FindSystemTimeZoneById(plantOptions.Value.TimeZone);
    }

    public async Task<IReadOnlyList<OeeReport>> GetDailyOeeAsync(DateOnly shiftDate, CancellationToken ct)
    {
        var totals = await _store.GetDailyTotalsAsync(shiftDate, ct);
        return totals.Select(ToReport).ToList();
    }

    public async Task<IReadOnlyList<OeeReport>> GetShiftOeeAsync(DateOnly shiftDate, CancellationToken ct)
    {
        var totals = await _store.GetShiftTotalsAsync(shiftDate, ct);
        return totals.Select(ToReport).ToList();
    }

    public async Task<IReadOnlyList<ParetoItem>> GetDowntimeParetoAsync(
        DateOnly from, DateOnly to, DateTimeOffset now, CancellationToken ct)
    {
        var fromUtc = ToUtc(from);
        var toUtc = ToUtc(to.AddDays(1));

        var downtimes = await _store.GetDowntimesAsync(fromUtc, toUtc, ct);

        var groups = downtimes
            .GroupBy(d => d.ReasonName ?? UnclassifiedReason)
            .Select(g => new
            {
                Reason = g.Key,
                Count = g.Count(),
                Minutes = g.Sum(d => ((d.EndedAt ?? now) - d.StartedAt).TotalMinutes)  // los abiertos cuentan hasta ahorita
            })
            .OrderByDescending(g => g.Minutes)
            .ToList();

        var totalMinutes = groups.Sum(g => g.Minutes);
        var cumulative = 0.0;
        var result = new List<ParetoItem>();

        foreach (var g in groups)
        {
            var percent = totalMinutes > 0 ? g.Minutes / totalMinutes : 0;
            cumulative += percent;
            result.Add(new ParetoItem(g.Reason, g.Count, Math.Round(g.Minutes, 1), percent, cumulative));
        }

        return result;
    }

    internal static OeeReport ToReport(OeeTotals t)
    {
        var result = OeeCalculator.Calculate(new OeeInput(
            PlannedMinutes: t.PlannedSec / 60.0,
            DowntimeMinutes: t.DowntimeSec / 60.0,
            IdealCycleMinutes: t.IdealCycleSec / 60.0,
            TotalCount: t.TotalCount,
            BadCount: t.BadCount));

        return new OeeReport(
            t.MachineCode,
            t.ShiftCode,
            Math.Round(t.PlannedSec / 60.0, 1),
            Math.Round(t.DowntimeSec / 60.0, 1),
            t.TotalCount,
            t.BadCount,
            result.Availability,
            result.Performance,
            result.Quality,
            result.Oee,
            result.IsSuspicious);
    }

    // el usuario pide fechas de la planta, la base está en UTC
    private DateTimeOffset ToUtc(DateOnly plantDate)
    {
        var localMidnight = plantDate.ToDateTime(TimeOnly.MinValue);
        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localMidnight, _plantTimeZone), TimeSpan.Zero);
    }
}