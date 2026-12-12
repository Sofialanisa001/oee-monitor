using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Domain.Downtimes;

public static class DowntimeDeriver
{
    public static IReadOnlyList<DowntimeInterval> Derive(
        IEnumerable<(DateTimeOffset OccurredAt, MachineEventType Type)> events,
        TimeSpan minorStopThreshold,
        DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(minorStopThreshold, TimeSpan.Zero);

        DateTimeOffset? openStart = null;
        var result = new List<DowntimeInterval>();

        foreach (var (occurredAt, type) in events.OrderBy(e => e.OccurredAt))
        {
            if (type == MachineEventType.Stopped && openStart == null)
            {
                openStart = occurredAt;
            }
            else if (type == MachineEventType.Started && openStart != null)
            {
                if (occurredAt - openStart.Value >= minorStopThreshold)
                {
                    result.Add(new DowntimeInterval(openStart.Value, occurredAt));
                }

                openStart = null;
            }
        }

        if (openStart != null && (now - openStart.Value) >= minorStopThreshold)
        {
            result.Add(new DowntimeInterval(openStart.Value, null));
        }

        return result;
    }
}