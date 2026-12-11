namespace OeeMonitor.Simulator.Contracts;

public sealed record MachineEventDto(
    Guid SourceEventId,
    string MachineCode,
    DateTimeOffset OccurredAt,
    MachineEventType Type,
    int? Quantity,
    string? ProductSku
);