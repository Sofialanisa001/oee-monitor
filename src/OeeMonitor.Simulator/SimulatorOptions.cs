namespace OeeMonitor.Simulator;

public sealed class SimulatorOptions
{
    public const string SectionName = "Simulator";

    public List<string> Machines { get; set; } = [];
    public int SendEverySeconds { get; set; } = 5;
}