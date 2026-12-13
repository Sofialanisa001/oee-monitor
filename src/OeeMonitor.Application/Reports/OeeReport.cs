namespace OeeMonitor.Application.Reports;

public sealed record OeeReport(
    string MachineCode,
    string? ShiftCode,
    double PlannedMinutes,
    double DowntimeMinutes,
    int TotalCount,
    int BadCount,
    double? Availability,
    double? Performance,
    double? Quality,
    double? Oee,
    bool IsSuspicious);