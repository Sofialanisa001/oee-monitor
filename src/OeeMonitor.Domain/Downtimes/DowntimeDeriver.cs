using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Domain.Downtimes;

// convierte los Stopped/Started de una máquina en paros
// no toca la base ni el reloj, si son los mismos eventos y el mismo now es el mismo resultado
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
            // un Stopped repetido no abre otro paro
            if (type == MachineEventType.Stopped && openStart == null)
            {
                openStart = occurredAt;
            }
            else if (type == MachineEventType.Started && openStart != null)
            {
                // menos que el umbral es un microparo y no se guarda
                if (occurredAt - openStart.Value >= minorStopThreshold)
                {
                    result.Add(new DowntimeInterval(openStart.Value, occurredAt));
                }

                openStart = null;
            }
        }

        // sigue parada, solo cuenta si ya pasó el umbral, si no todavía puede ser microparo
        if (openStart != null && (now - openStart.Value) >= minorStopThreshold)
        {
            result.Add(new DowntimeInterval(openStart.Value, null));
        }

        return result;
    }
}