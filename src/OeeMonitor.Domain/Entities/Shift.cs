namespace OeeMonitor.Domain.Entities;

public class Shift
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public required TimeOnly StartTime { get; set; }
    public required TimeOnly EndTime { get; set; }
    public bool IsActive { get; set; } = true;
    public bool CrossesMidnight => EndTime <= StartTime;
}