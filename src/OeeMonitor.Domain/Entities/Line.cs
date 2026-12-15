namespace OeeMonitor.Domain.Entities;

public class Line
{
    public const int DefaultMinorStopThresholdSec = 120;

    public int Id { get; set; }
    public required string Name { get; set; }
    public int? ConstraintMachineId { get; set; } // TODO: cuello de botella -> todavía no se usa en los cálculos
    public int MinorStopThresholdSec { get; set; } = DefaultMinorStopThresholdSec; // paros más cortos que esto son microparos y no se registran
    public bool IsActive { get; set; } = true;

}