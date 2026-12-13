using OeeMonitor.Domain.Downtimes;
using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Application.Aggregates;

public interface IHourlyAggregateStore
{
    Task<IReadOnlyList<int>> GetActiveMachineIdsAsync(CancellationToken ct);
    Task<IReadOnlyList<Shift>> GetActiveShiftsAsync(CancellationToken ct);
    Task<IReadOnlyList<ShiftBreak>> GetBreaksAsync(CancellationToken ct);

    Task<IReadOnlyList<DowntimeInterval>> GetDowntimesAsync(
        int machineId, DateTimeOffset from, DateTimeOffset to, CancellationToken ct);

    Task<(int Total, int Bad)> GetCountsAsync(
        int machineId, DateTimeOffset from, DateTimeOffset to, CancellationToken ct);

    Task<IReadOnlyList<HourlyAggregate>> GetAggregatesAsync(
        int machineId, DateTimeOffset from, DateTimeOffset to, CancellationToken ct);

    void Add(HourlyAggregate aggregate);
    void DiscardChanges();
    Task SaveChangesAsync(CancellationToken ct);
}