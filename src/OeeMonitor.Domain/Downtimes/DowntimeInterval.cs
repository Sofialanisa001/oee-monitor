namespace OeeMonitor.Domain.Downtimes;

public sealed record DowntimeInterval(DateTimeOffset StartedAt, DateTimeOffset? EndedAt);