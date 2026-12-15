using Microsoft.Extensions.Options;

using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Application.Downtimes;

public sealed class DowntimeClassificationService
{
    private readonly IDowntimeClassificationStore _store;
    private readonly TimeZoneInfo _plantTimeZone;

    public DowntimeClassificationService(IDowntimeClassificationStore store, IOptions<PlantOptions> plantOptions)
    {
        _store = store;
        _plantTimeZone = TimeZoneInfo.FindSystemTimeZoneById(plantOptions.Value.TimeZone);
    }

    public Task<IReadOnlyList<DowntimeItem>> ListAsync(DateOnly date, bool unclassifiedOnly, CancellationToken ct)
        => _store.ListAsync(ToUtc(date), ToUtc(date.AddDays(1)), unclassifiedOnly, ct);

    public Task<IReadOnlyList<ReasonItem>> ListReasonsAsync(CancellationToken ct)
        => _store.GetActiveReasonsAsync(ct);

    public async Task<ClassifyOutcome> ClassifyAsync(
        long downtimeId, string reasonCode, int userId, UserRole role, DateTimeOffset now, CancellationToken ct)
    {
        var downtime = await _store.GetDowntimeAsync(downtimeId, ct);
        if (downtime is null)
        {
            return ClassifyOutcome.DowntimeNotFound;
        }

        // el operador clasifica paros nuevos, cambiar una clasificación es del supervisor.
        if (downtime.ReasonId is not null && role != UserRole.Supervisor)
        {
            return ClassifyOutcome.AlreadyClassified;
        }

        var reasonId = await _store.GetActiveReasonIdAsync(reasonCode.Trim(), ct);
        if (reasonId is null)
        {
            return ClassifyOutcome.UnknownReason;
        }

        downtime.ReasonId = reasonId;
        downtime.ClassifiedAt = now;
        downtime.ClassifiedByUserId = userId;

        return await _store.TrySaveChangesAsync(ct)
            ? ClassifyOutcome.Classified
            : ClassifyOutcome.Conflict;
    }

    // igual que en ReportService, si se usa en un tercer lado lo saco a un helper
    private DateTimeOffset ToUtc(DateOnly plantDate)
    {
        var localMidnight = plantDate.ToDateTime(TimeOnly.MinValue);
        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localMidnight, _plantTimeZone), TimeSpan.Zero);
    }
}
