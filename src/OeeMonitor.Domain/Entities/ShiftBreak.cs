namespace OeeMonitor.Domain.Entities;

public class ShiftBreak
{
    public int Id { get; set; }
    public int ShiftId { get; set; }
    public required string Name { get; set; }
    public required TimeOnly StartTime { get; set; }
    public required TimeOnly EndTime { get; set; }
}