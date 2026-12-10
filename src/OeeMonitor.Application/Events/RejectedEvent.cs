namespace OeeMonitor.Application.Events;

public sealed record RejectedEvent(int Index, Guid SourceEventId, string Reason);