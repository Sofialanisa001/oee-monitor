using OeeMonitor.Domain.Downtimes;
using OeeMonitor.Domain.Entities;
using OeeMonitor.Domain.Shifts;

namespace OeeMonitor.Domain.Aggregates;

// minuto a minuto porque un turno o un descanso puede empezar a la mitad de la hora
public static class HourlyAggregator
{
    public static HourlyTime Compute(
        DateTimeOffset hourStart,
        DateTimeOffset now,
        TimeZoneInfo plantTimeZone,
        IReadOnlyList<Shift> shifts,
        IReadOnlyList<ShiftBreak> breaks,
        IReadOnlyList<DowntimeInterval> downtimes)
    {
        var hourEnd = hourStart.AddHours(1);
        // la hora en curso solo se cuenta hasta now
        var limit = now < hourEnd ? now : hourEnd;

        double planned = 0;
        double downtime = 0;

        for(var minute = hourStart; minute < limit; minute = minute.AddMinutes(1))
        {
            var minuteEnd = minute.AddMinutes(1) < limit ? minute.AddMinutes(1) : limit;  // el último minuto puede quedar a medias

            var local = TimeZoneInfo.ConvertTime(minute, plantTimeZone).DateTime;
            if(!ShiftCalendar.IsPlannedTime(shifts, breaks, local))
            {
                continue;
            }

            var minuteSeconds = (minuteEnd - minute).TotalSeconds;
            planned += minuteSeconds;

            var minuteDowntime = downtimes.Sum(d => OverlapSeconds(d.StartedAt, d.EndedAt ?? now, minute, minuteEnd));
            // si dos paros se enciman no pueden sumar más que el minuto
            downtime += Math.Min(minuteDowntime, minuteSeconds);
        }
        return new HourlyTime((int)Math.Round(planned), (int)Math.Round(downtime));
    }
    private static double OverlapSeconds(DateTimeOffset aStart, DateTimeOffset aEnd, DateTimeOffset bStart, DateTimeOffset bEnd)
    {
        var start = aStart > bStart ? aStart : bStart;
        var end = aEnd < bEnd ? aEnd : bEnd;
        return end > start ? (end - start).TotalSeconds : 0;
    }
}