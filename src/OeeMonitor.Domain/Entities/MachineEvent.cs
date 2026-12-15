using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Domain.Entities;

public class MachineEvent
{
    public long Id { get; init; }
    public required Guid SourceEventId { get; init; }  // lo genera la máquina, es lo que evita duplicados
    public required int MachineId { get; init; }
    public required DateTimeOffset OccurredAt { get; init; }
    public required MachineEventType Type { get; init; }
    public int? Quantity { get; init; }
    public int? ProductId { get; init; }
    public int? RecordedByUserId { get; init; }
    public required DateTimeOffset ReceivedAt { get; init; }  // cuando llegó al server
}