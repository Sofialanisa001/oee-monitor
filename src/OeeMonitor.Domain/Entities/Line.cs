namespace OeeMonitor.Domain.Entities;

public class Line
{
    public const int DefaultMinorStopThresholdSec = 120;

    public int Id { get; set; }
    public required string Name { get; set; }
    public int? ConstraintMachineId { get; set; }
    public int MinorStopThresholdSec { get; set; } = DefaultMinorStopThresholdSec;
    public bool IsActive { get; set; } = true;

}