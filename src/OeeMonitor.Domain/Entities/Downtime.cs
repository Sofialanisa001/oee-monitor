namespace OeeMonitor.Domain.Entities;

public class Downtime
{
    public long Id { get; init; }
    public required int MachineId { get; init; }
    public required DateTimeOffset StartedAt { get; init; }
    public DateTimeOffset? EndedAt { get; set; }  // null = sigue parada
    public int? ReasonId { get; set; }
    public DateTimeOffset? ClassifiedAt { get; set; }
    public int? ClassifiedByUserId { get; set; }
    public TimeSpan? Duration => EndedAt - StartedAt;
}