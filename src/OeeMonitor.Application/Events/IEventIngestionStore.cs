using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Application.Events;

public interface IEventIngestionStore
{
    Task<IReadOnlyDictionary<string, MachineInfo>> GetMachinesByCodeAsync(
        IReadOnlyCollection<string> machineCodes, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<string, int>> GetProductIdsBySkuAsync(
        IReadOnlyCollection<string> skus, CancellationToken cancellationToken);

    Task<IReadOnlySet<Guid>> GetExistingSourceEventIdsAsync(
        IReadOnlyCollection<Guid> sourceEventIds, CancellationToken cancellationToken);

    Task AddEventsAsync(
        IReadOnlyList<MachineEvent> events, CancellationToken cancellationToken);
}