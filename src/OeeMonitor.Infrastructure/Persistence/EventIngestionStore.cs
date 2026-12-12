using Microsoft.EntityFrameworkCore;

using OeeMonitor.Application.Events;
using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Infrastructure.Persistence;

public sealed class EventIngestionStore : IEventIngestionStore
{
    private readonly OeeDbContext _context;

    public EventIngestionStore(OeeDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyDictionary<string, MachineInfo>> GetMachinesByCodeAsync(
        IReadOnlyCollection<string> machineCodes, CancellationToken cancellationToken)
    {
        if (machineCodes.Count == 0) return new Dictionary<string, MachineInfo>();

        var machines = await _context.Machines
            .AsNoTracking()
            .Where(m => machineCodes.Contains(m.Code))
            .Select(m => new { m.Code, m.Id, m.IsActive })
            .ToListAsync(cancellationToken);

        return machines.ToDictionary(m => m.Code, m => new MachineInfo(m.Id, m.IsActive));
    }

    public async Task<IReadOnlyDictionary<string, int>> GetProductIdsBySkuAsync(
        IReadOnlyCollection<string> skus, CancellationToken cancellationToken)
    {
        if (skus.Count == 0) return new Dictionary<string, int>();

        var products = await _context.Products
            .AsNoTracking()
            .Where(p => skus.Contains(p.Sku))
            .Select(p => new { p.Sku, p.Id })
            .ToListAsync(cancellationToken);

        return products.ToDictionary(p => p.Sku, p => p.Id);
    }

    public async Task<IReadOnlySet<Guid>> GetExistingSourceEventIdsAsync(
        IReadOnlyCollection<Guid> sourceEventIds, CancellationToken cancellationToken)
    {
        if (sourceEventIds.Count == 0) return new HashSet<Guid>();

        var existingIds = await _context.MachineEvents
            .AsNoTracking()
            .Where(e => sourceEventIds.Contains(e.SourceEventId))
            .Select(e => e.SourceEventId)
            .ToListAsync(cancellationToken);

        return existingIds.ToHashSet();
    }

    public async Task AddEventsAsync(
        IReadOnlyList<MachineEvent> events, CancellationToken cancellationToken)
    {
        _context.MachineEvents.AddRange(events);
        await _context.SaveChangesAsync(cancellationToken);
    }
}