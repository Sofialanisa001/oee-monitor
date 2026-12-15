using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Application.Downtimes;

public interface IDowntimeClassificationStore
{
    Task<IReadOnlyList<DowntimeItem>> ListAsync(
        DateTimeOffset start, DateTimeOffset end, bool unclassifiedOnly, CancellationToken ct);

    Task<Downtime?> GetDowntimeAsync(long id, CancellationToken ct);

    Task<int?> GetActiveReasonIdAsync(string code, CancellationToken ct);

    Task<IReadOnlyList<ReasonItem>> GetActiveReasonsAsync(CancellationToken ct);

    Task<bool> TrySaveChangesAsync(CancellationToken ct);
}
