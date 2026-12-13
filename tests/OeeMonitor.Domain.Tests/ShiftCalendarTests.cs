using System.Globalization;
using OeeMonitor.Domain.Entities;
using OeeMonitor.Domain.Shifts;

namespace OeeMonitor.Domain.Tests;

public class ShiftCalendarTests
{
    private static readonly IReadOnlyList<Shift> Shifts =
    [
        new Shift { Id = 1, Code = "T1", Name = "Matutino", StartTime = new(6, 0), EndTime = new(14, 0) },
        new Shift { Id = 2, Code = "T2", Name = "Vespertino", StartTime = new(14, 0), EndTime = new(22, 0) },
        new Shift { Id = 3, Code = "T3", Name = "Nocturno", StartTime = new(22, 0), EndTime = new(6, 0) },
    ];

    [Theory]
    [InlineData("2026-12-13 23:30:00", "T3", "2026-12-13")]
    [InlineData("2026-12-14 02:00:00", "T3", "2026-12-13")]
    [InlineData("2026-12-14 05:59:59", "T3", "2026-12-13")]
    [InlineData("2026-12-14 06:00:00", "T1", "2026-12-14")]
    [InlineData("2026-12-14 14:00:00", "T2", "2026-12-14")]
    public void Resolve_LocalTime_ReturnsShiftAndShiftDate(string localTime, string expectedCode, string expectedDate)
    {
        var slot = ShiftCalendar.Resolve(Shifts, DateTime.Parse(localTime, CultureInfo.InvariantCulture));

        Assert.NotNull(slot);
        Assert.Equal(expectedCode, slot.Shift.Code);
        Assert.Equal(DateOnly.Parse(expectedDate, CultureInfo.InvariantCulture), slot.ShiftDate);
    }

    [Fact]
    public void Resolve_TimeOutsideAnyShift_ReturnsNull()
    {
        IReadOnlyList<Shift> twoShifts =
        [
            new Shift { Id = 1, Code = "T1", Name = "Matutino", StartTime = new(6, 0), EndTime = new(14, 0) },
            new Shift { Id = 2, Code = "T2", Name = "Vespertino", StartTime = new(14, 0), EndTime = new(22, 0) },
        ];

        var slot = ShiftCalendar.Resolve(twoShifts, new DateTime(2026, 12, 13, 23, 0, 0));

        Assert.Null(slot);
    }

    private static readonly IReadOnlyList<Shift> MidnightShifts =
    [
        new Shift { Id = 1, Code = "A", Name = "Madrugada", StartTime = new(0, 0), EndTime = new(8, 0) },
        new Shift { Id = 2, Code = "B", Name = "Día", StartTime = new(8, 0), EndTime = new(16, 0) },
        new Shift { Id = 3, Code = "C", Name = "Tarde", StartTime = new(16, 0), EndTime = new(0, 0) },
    ];

    [Theory]
    [InlineData("2026-12-14 00:30:00", "A", "2026-12-14")]
    [InlineData("2026-12-14 23:00:00", "C", "2026-12-14")]
    [InlineData("2026-12-15 00:00:00", "A", "2026-12-15")]
    public void Resolve_ShiftEndingAtMidnight_ReturnsSameDayShiftDate(string localTime, string expectedCode, string expectedDate)
    {
        var slot = ShiftCalendar.Resolve(MidnightShifts, DateTime.Parse(localTime, CultureInfo.InvariantCulture));

        Assert.NotNull(slot);
        Assert.Equal(expectedCode, slot.Shift.Code);
        Assert.Equal(DateOnly.Parse(expectedDate, CultureInfo.InvariantCulture), slot.ShiftDate);
    }

    private static readonly IReadOnlyList<ShiftBreak> Breaks =
    [
        new ShiftBreak { Id = 1, ShiftId = 1, Name = "Comida", StartTime = new(10, 0), EndTime = new(10, 30) },
        new ShiftBreak { Id = 2, ShiftId = 2, Name = "Comida", StartTime = new(18, 0), EndTime = new(18, 30) },
        new ShiftBreak { Id = 3, ShiftId = 3, Name = "Comida", StartTime = new(2, 0), EndTime = new(2, 30) },
    ];

    [Theory]
    [InlineData("2026-12-14 09:59:00", true)]
    [InlineData("2026-12-14 10:15:00", false)]
    [InlineData("2026-12-14 10:30:00", true)]
    [InlineData("2026-12-15 02:15:00", false)]
    [InlineData("2026-12-14 23:00:00", true)]
    public void IsPlannedTime_LocalTime_ExcludesBreaks(string localTime, bool expected)
    {
        var result = ShiftCalendar.IsPlannedTime(Shifts, Breaks, DateTime.Parse(localTime, CultureInfo.InvariantCulture));

        Assert.Equal(expected, result);
    }
}