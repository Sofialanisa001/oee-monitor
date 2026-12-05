namespace OeeMonitor.Domain.Entities;

public class Machine
{
    public int Id { get; set; }
    public int? LineId { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public bool IsActive { get; set; } = true;
}