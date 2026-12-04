namespace OeeMonitor.Domain.Oee;

public sealed record OeeResult(bool IsSuspicious, double? Availability, double? Performance, double? Quality, double? Oee)
{
    public static OeeResult NoData() => new OeeResult(false, null, null, null, null);
}