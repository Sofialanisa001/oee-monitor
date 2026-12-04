namespace OeeMonitor.Domain.Oee;

public sealed record OeeInput(double PlannedMinutes, double DowntimeMinutes, double IdealCycleMinutes, int TotalCount, int BadCount);