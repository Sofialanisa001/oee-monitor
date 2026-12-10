namespace OeeMonitor.Application.Events;

public sealed record IngestEventsRequest(IReadOnlyList<MachineEventDto> Events);