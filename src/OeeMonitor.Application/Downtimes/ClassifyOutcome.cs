namespace OeeMonitor.Application.Downtimes;

public enum ClassifyOutcome
{
    Classified,
    DowntimeNotFound,
    UnknownReason,
    AlreadyClassified,
    Conflict
}