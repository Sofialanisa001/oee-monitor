namespace OeeMonitor.Application.Downtimes;

public record MachineThreshold(int MachineId, TimeSpan MinorStopThreshold);