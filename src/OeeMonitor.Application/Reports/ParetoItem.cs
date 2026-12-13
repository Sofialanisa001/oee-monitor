namespace OeeMonitor.Application.Reports;

public sealed record ParetoItem(
    string Reason,
    int Count,
    double Minutes,
    double Percent,
    double CumulativePercent);