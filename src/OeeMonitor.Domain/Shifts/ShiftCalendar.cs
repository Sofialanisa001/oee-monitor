using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Domain.Shifts;

public static class ShiftCalendar
{
    public static ShiftSlot? Resolve(IReadOnlyList<Shift> shifts, DateTime plantLocalTime)
    {
        var time = TimeOnly.FromDateTime(plantLocalTime);
        var date = DateOnly.FromDateTime(plantLocalTime);

        foreach (var shift in shifts)
        {
            if (!IsWithin(shift.StartTime, shift.EndTime, time))
            {
                continue;
            }

            var shiftDate = shift.CrossesMidnight && time < shift.EndTime
                ? date.AddDays(-1)
                : date;

            return new ShiftSlot(shift, shiftDate);
        }

        return null;
    }

    public static bool IsPlannedTime(
        IReadOnlyList<Shift> shifts,
        IReadOnlyList<ShiftBreak> breaks,
        DateTime plantLocalTime)
    {
        var slot = Resolve(shifts, plantLocalTime);
        if (slot is null)
        {
            return false;
        }

        var time = TimeOnly.FromDateTime(plantLocalTime);
        var inBreak = breaks.Any(b => b.ShiftId == slot.Shift.Id && IsWithin(b.StartTime, b.EndTime, time));

        return !inBreak;
    }

    private static bool IsWithin(TimeOnly start, TimeOnly end, TimeOnly t)
        => end > start
            ? start <= t && t < end
            : t >= start || t < end;
}