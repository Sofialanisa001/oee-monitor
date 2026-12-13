namespace OeeMonitor.Application.Reports;

public sealed record DowntimeDuration(string? ReasonName, DateTimeOffset StartedAt, DateTimeOffset? EndedAt);