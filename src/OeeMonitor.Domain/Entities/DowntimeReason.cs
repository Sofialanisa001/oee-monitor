using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Domain.Entities;

public class DowntimeReason
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public required LossCategory LossCategory { get; set; }
    public required bool IsPlanned { get; set; }  // por ejemplo cambio de molde
    public bool IsActive { get; set; } = true;
}