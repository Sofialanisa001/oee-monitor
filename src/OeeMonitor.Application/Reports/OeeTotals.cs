namespace OeeMonitor.Application.Reports;

public sealed record OeeTotals(
    string MachineCode,
    string? ShiftCode,
    double IdealCycleSec,
    int PlannedSec,
    int DowntimeSec,
    int TotalCount,
    int BadCount);