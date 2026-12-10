using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Application.Events;

public sealed record MachineEventDto(
    Guid SourceEventId,
    string MachineCode,
    DateTimeOffset OccurredAt,
    MachineEventType Type,
    int? Quantity,
    string? ProductSku);