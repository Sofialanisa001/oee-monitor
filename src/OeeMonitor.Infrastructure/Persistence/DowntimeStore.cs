using Microsoft.EntityFrameworkCore;

using OeeMonitor.Application.Downtimes;
using OeeMonitor.Domain.Entities;
using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Infrastructure.Persistence;

public class DowntimeStore : IDowntimeStore
{
    private readonly OeeDbContext _context;

    public DowntimeStore(OeeDbContext context)
    {
        _context = context;
    }
    public async Task<IReadOnlyList<MachineThreshold>> GetMachinesAsync(CancellationToken ct)
    {
        var rows = await (
            from m in _context.Machines.AsNoTracking()
            // máquina sin línea usa el umbral por defecto
            join l in _context.Lines.AsNoTracking()
                on m.LineId equals (int?)l.Id into lines
            from l in lines.DefaultIfEmpty()
            select new
            {
                m.Id,
                ThresholdSec = (int?)l.MinorStopThresholdSec
            }
        ).ToListAsync(ct);

        return rows
        .Select(x => new MachineThreshold(
            x.Id,
            TimeSpan.FromSeconds(x.ThresholdSec ?? Line.DefaultMinorStopThresholdSec)))
        .ToList();
    }

    public async Task<IReadOnlyList<(DateTimeOffset OccurredAt, MachineEventType Type)>> GetStateEventsAsync(
    int machineId,
    DateTimeOffset from,
    CancellationToken ct)
    {
        var rows = await _context.MachineEvents
            .AsNoTracking()
            .Where(e => e.MachineId == machineId
                    && e.OccurredAt >= from
                    && (e.Type == MachineEventType.Started || e.Type == MachineEventType.Stopped))
            .OrderBy(e => e.OccurredAt)
            .Select(e => new { e.OccurredAt, e.Type })
            .ToListAsync(ct);

        return rows.Select(r => (r.OccurredAt, r.Type)).ToList();
    }

    public async Task<IReadOnlyList<Downtime>> GetDowntimesAsync(int machineId, DateTimeOffset from, CancellationToken ct)
    {
        return await _context.Downtimes
            .Where(d => d.MachineId == machineId
                     && (d.EndedAt == null || d.StartedAt >= from))
            .OrderBy(d => d.StartedAt)
            .ToListAsync(ct);
    }

    public void Add(Downtime downtime) => _context.Downtimes.Add(downtime);

    public void Remove(Downtime downtime) => _context.Downtimes.Remove(downtime);

    public void DiscardChanges() => _context.ChangeTracker.Clear();

    public Task SaveChangesAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);
}