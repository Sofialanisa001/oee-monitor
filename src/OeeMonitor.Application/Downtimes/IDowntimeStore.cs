using OeeMonitor.Domain.Entities;
using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Application.Downtimes;

public interface IDowntimeStore
{
    Task<IReadOnlyList<MachineThreshold>> GetMachinesAsync(CancellationToken ct);
    Task<IReadOnlyList<(DateTimeOffset OccurredAt, MachineEventType Type)>> GetStateEventsAsync(int machineId, DateTimeOffset from, CancellationToken ct);
    Task<IReadOnlyList<Downtime>> GetDowntimesAsync(int machineId, DateTimeOffset from, CancellationToken ct);
    void Add(Downtime downtime);
    void Remove(Downtime downtime);
    void DiscardChanges();
    Task SaveChangesAsync(CancellationToken ct);
}