using Microsoft.EntityFrameworkCore;
using OeeMonitor.Application.Aggregates;
using OeeMonitor.Domain.Downtimes;
using OeeMonitor.Domain.Entities;
using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Infrastructure.Persistence;

public sealed class HourlyAggregateStore : IHourlyAggregateStore
{
    private readonly OeeDbContext _context;

    public HourlyAggregateStore(OeeDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<int>> GetActiveMachineIdsAsync(CancellationToken ct)
        => await _context.Machines.AsNoTracking().Where(m => m.IsActive).Select(m => m.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<Shift>> GetActiveShiftsAsync(CancellationToken ct)
        => await _context.Shifts.AsNoTracking().Where(s => s.IsActive).ToListAsync(ct);

    public async Task<IReadOnlyList<ShiftBreak>> GetBreaksAsync(CancellationToken ct)
        => await _context.ShiftBreaks.AsNoTracking().ToListAsync(ct);

    public async Task<IReadOnlyList<DowntimeInterval>> GetDowntimesAsync(
        int machineId,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken ct)
    {
        var rows = await _context.Downtimes
            .AsNoTracking()
            .Where(d => d.MachineId == machineId
                     // cualquier paro que se encime con el rango, aunque haya empezado antes
                     && d.StartedAt < to
                     && (d.EndedAt == null || d.EndedAt > from))
            .Select(d => new { d.StartedAt, d.EndedAt })
            .ToListAsync(ct);

        return rows.Select(d => new DowntimeInterval(d.StartedAt, d.EndedAt)).ToList();
    }

    public async Task<(int Total, int Bad)> GetCountsAsync(
        int machineId,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken ct)
    {
        var sums = await _context.MachineEvents
            .AsNoTracking()
            .Where(e => e.MachineId == machineId
                     && e.OccurredAt >= from
                     && e.OccurredAt < to
                     && (e.Type == MachineEventType.Produced || e.Type == MachineEventType.Rejected))
            // una sola consulta para producidas y rechazadas
            .GroupBy(e => e.Type)
            .Select(g => new { Type = g.Key, Quantity = g.Sum(e => e.Quantity) ?? 0 })
            .ToListAsync(ct);

        var total = sums.Where(s => s.Type == MachineEventType.Produced).Sum(s => s.Quantity);
        var bad = sums.Where(s => s.Type == MachineEventType.Rejected).Sum(s => s.Quantity);
        return (total, bad);
    }

    public async Task<IReadOnlyList<HourlyAggregate>> GetAggregatesAsync(
        int machineId,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken ct)
    {
        // con tracking para poder actualizarlos
        return await _context.HourlyAggregates
            .Where(a => a.MachineId == machineId && a.HourStart >= from && a.HourStart < to)
            .ToListAsync(ct);
    }

    public void Add(HourlyAggregate aggregate) => _context.HourlyAggregates.Add(aggregate);

    public void DiscardChanges() => _context.ChangeTracker.Clear();

    public Task SaveChangesAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);
}