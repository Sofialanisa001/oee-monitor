namespace OeeMonitor.Application.Reports;

public interface IReportStore
{
    Task<IReadOnlyList<OeeTotals>> GetDailyTotalsAsync(DateOnly shiftDate, CancellationToken ct);
    Task<IReadOnlyList<OeeTotals>> GetShiftTotalsAsync(DateOnly shiftDate, CancellationToken ct);
    Task<IReadOnlyList<DowntimeDuration>> GetDowntimesAsync(DateTimeOffset start, DateTimeOffset end, CancellationToken ct);
    Task<IReadOnlyList<MachineCycle>> GetActiveMachinesAsync(CancellationToken ct);
}