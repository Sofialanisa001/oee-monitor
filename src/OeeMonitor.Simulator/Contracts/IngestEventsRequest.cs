namespace OeeMonitor.Simulator.Contracts;

public sealed record IngestEventsRequest(IReadOnlyList<MachineEventDto> Events);