using Microsoft.EntityFrameworkCore;

using OeeMonitor.Application.Downtimes;
using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Infrastructure.Persistence;

public sealed class DowntimeClassificationStore : IDowntimeClassificationStore
{
    private readonly OeeDbContext _db;

    public DowntimeClassificationStore(OeeDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<DowntimeItem>> ListAsync(
        DateTimeOffset start, DateTimeOffset end, bool unclassifiedOnly, CancellationToken ct)
    {
        var query =
            from d in _db.Downtimes.AsNoTracking()
            join m in _db.Machines on d.MachineId equals m.Id
            // left join para que salgan también los que no tienen causa
            join r in _db.DowntimeReasons on d.ReasonId equals r.Id into reasons
            from r in reasons.DefaultIfEmpty()
            where d.StartedAt >= start && d.StartedAt < end
            where !unclassifiedOnly || d.ReasonId == null
            orderby d.StartedAt descending
            select new DowntimeItem(
                d.Id,
                m.Code,
                d.StartedAt,
                d.EndedAt,
                r == null ? null : r.Code,
                r == null ? null : r.Name,
                d.ClassifiedAt);

        return await query.ToListAsync(ct);
    }

    public Task<Downtime?> GetDowntimeAsync(long id, CancellationToken ct)
        => _db.Downtimes.FirstOrDefaultAsync(d => d.Id == id, ct);

    public Task<int?> GetActiveReasonIdAsync(string code, CancellationToken ct)
        => _db.DowntimeReasons
            .Where(r => r.Code == code && r.IsActive)
            .Select(r => (int?)r.Id)  // sin el cast regresaría 0 en vez de null
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<ReasonItem>> GetActiveReasonsAsync(CancellationToken ct)
        => await _db.DowntimeReasons
            .AsNoTracking()
            .Where(r => r.IsActive)
            .OrderBy(r => r.Code)
            .Select(r => new ReasonItem(r.Code, r.Name, r.IsPlanned))
            .ToListAsync(ct);

    public async Task<bool> TrySaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await _db.SaveChangesAsync(ct);
            return true;
        }
        // alguien cambió el paro entre que lo leí y lo guardé
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }
}
