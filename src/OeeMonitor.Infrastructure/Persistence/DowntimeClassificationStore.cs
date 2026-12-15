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
            .Select(r => (int?)r.Id)
            .FirstOrDefaultAsync(ct);

    public async Task<bool> TrySaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await _db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }
}
