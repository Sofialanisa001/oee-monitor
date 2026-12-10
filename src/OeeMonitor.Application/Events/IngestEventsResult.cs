namespace OeeMonitor.Application.Events;

public sealed record IngestEventsResult(int Received, int Inserted, int Duplicates, IReadOnlyList<RejectedEvent> Rejected);