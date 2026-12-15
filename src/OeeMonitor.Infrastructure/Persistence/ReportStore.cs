using Microsoft.EntityFrameworkCore;
using OeeMonitor.Application.Reports;

namespace OeeMonitor.Infrastructure.Persistence;

public sealed class ReportStore : IReportStore
{
    private readonly OeeDbContext _context;

    public ReportStore(OeeDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<OeeTotals>> GetDailyTotalsAsync(DateOnly shiftDate, CancellationToken ct)
    {
        var rows = await (
            from a in _context.HourlyAggregates.AsNoTracking()
            join m in _context.Machines.AsNoTracking() on a.MachineId equals m.Id
            where a.ShiftDate == shiftDate
            group a by new { m.Code, m.IdealCycleSec } into g
            orderby g.Key.Code
            select new
            {
                g.Key.Code,
                g.Key.IdealCycleSec,
                PlannedSec = g.Sum(a => a.PlannedSec),
                DowntimeSec = g.Sum(a => a.DowntimeSec),
                TotalCount = g.Sum(a => a.TotalCount),
                BadCount = g.Sum(a => a.BadCount)
            }
        ).ToListAsync(ct);

        return rows
            .Select(r => new OeeTotals(r.Code, null, r.IdealCycleSec, r.PlannedSec, r.DowntimeSec, r.TotalCount, r.BadCount))
            .ToList();
    }

    public async Task<IReadOnlyList<OeeTotals>> GetShiftTotalsAsync(DateOnly shiftDate, CancellationToken ct)
    {
        var rows = await (
            from a in _context.HourlyAggregates.AsNoTracking()
            join m in _context.Machines.AsNoTracking() on a.MachineId equals m.Id
            join s in _context.Shifts.AsNoTracking() on a.ShiftId equals (int?)s.Id
            where a.ShiftDate == shiftDate
            group a by new { MachineCode = m.Code, m.IdealCycleSec, ShiftCode = s.Code } into g
            orderby g.Key.ShiftCode, g.Key.MachineCode
            select new
            {
                g.Key.MachineCode,
                g.Key.ShiftCode,
                g.Key.IdealCycleSec,
                PlannedSec = g.Sum(a => a.PlannedSec),
                DowntimeSec = g.Sum(a => a.DowntimeSec),
                TotalCount = g.Sum(a => a.TotalCount),
                BadCount = g.Sum(a => a.BadCount)
            }
        ).ToListAsync(ct);

        return rows
            .Select(r => new OeeTotals(r.MachineCode, r.ShiftCode, r.IdealCycleSec, r.PlannedSec, r.DowntimeSec, r.TotalCount, r.BadCount))
            .ToList();
    }

    public async Task<IReadOnlyList<MachineCycle>> GetActiveMachinesAsync(CancellationToken ct)
        => await _context.Machines
            .AsNoTracking()
            .Where(m => m.IsActive)
            .OrderBy(m => m.Code)
            .Select(m => new MachineCycle(m.Id, m.Code, m.IdealCycleSec))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<DowntimeDuration>> GetDowntimesAsync(
        DateTimeOffset start, DateTimeOffset end, CancellationToken ct)
    {
        var rows = await (
            from d in _context.Downtimes.AsNoTracking()
            join r in _context.DowntimeReasons.AsNoTracking() on d.ReasonId equals (int?)r.Id into reasons
            from r in reasons.DefaultIfEmpty()
            where d.StartedAt >= start && d.StartedAt < end
            select new { ReasonName = r != null ? r.Name : null, d.StartedAt, d.EndedAt }
        ).ToListAsync(ct);

        return rows.Select(x => new DowntimeDuration(x.ReasonName, x.StartedAt, x.EndedAt)).ToList();
    }
}