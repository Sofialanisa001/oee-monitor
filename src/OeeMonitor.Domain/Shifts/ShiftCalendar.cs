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
            if (!shift.CrossesMidnight)
            {
                if (shift.StartTime <= time && time < shift.EndTime)
                {
                    return new ShiftSlot(shift, date);
                }
            }
            else
            {
                if (time >= shift.StartTime)
                {
                    return new ShiftSlot(shift, date);
                }
                if (time < shift.EndTime)
                {
                    return new ShiftSlot(shift, date.AddDays(-1));
                }
            }
        }

        return null;
    }
}