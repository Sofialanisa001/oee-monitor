namespace OeeMonitor.Application.Downtimes;

public sealed record DowntimeItem(
    long Id,
    string MachineCode,
    DateTimeOffset StartedAt,
    DateTimeOffset? EndedAt,
    string? ReasonCode,
    string? ReasonName,
    DateTimeOffset? ClassifiedAt
);