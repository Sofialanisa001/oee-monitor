namespace OeeMonitor.Domain.Entities;

public class HourlyAggregate
{
    public long Id { get; set; }
    public required int MachineId { get; init; }
    public required DateTimeOffset HourStart { get; init; }
    public int? ShiftId { get; set; }
    public DateOnly? ShiftDate { get; set; }  // fecha de turno
    public int PlannedSec { get; set; }
    public int DowntimeSec { get; set; }
    public int TotalCount { get; set; }
    public int BadCount { get; set; }

    public DateTimeOffset CalculatedAt { get; set; }
}