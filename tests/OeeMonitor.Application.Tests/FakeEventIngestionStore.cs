using OeeMonitor.Application.Events;
using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Application.Tests;

public sealed class FakeEventIngestionStore : IEventIngestionStore
{
    public Dictionary<string, MachineInfo> Machines { get; } = new();
    public Dictionary<string, int> Products { get; } = new();
    public HashSet<Guid> ExistingIds { get; } = new();
    public List<MachineEvent> Saved { get; } = new();

    public Task<IReadOnlyDictionary<string, MachineInfo>> GetMachinesByCodeAsync(
        IReadOnlyCollection<string> machineCodes, CancellationToken cancellationToken)
        => Task.FromResult<IReadOnlyDictionary<string, MachineInfo>>(Machines);

    public Task<IReadOnlyDictionary<string, int>> GetProductIdsBySkuAsync(
        IReadOnlyCollection<string> skus, CancellationToken cancellationToken)
        => Task.FromResult<IReadOnlyDictionary<string, int>>(Products);

    public Task<IReadOnlySet<Guid>> GetExistingSourceEventIdsAsync(
        IReadOnlyCollection<Guid> sourceEventIds, CancellationToken cancellationToken)
        => Task.FromResult<IReadOnlySet<Guid>>(ExistingIds);

    public Task AddEventsAsync(IReadOnlyList<MachineEvent> events, CancellationToken cancellationToken)
    {
        Saved.AddRange(events);
        return Task.CompletedTask;
    }
}