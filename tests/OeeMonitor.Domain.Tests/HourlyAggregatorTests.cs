using OeeMonitor.Domain.Aggregates;
using OeeMonitor.Domain.Downtimes;
using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Domain.Tests;

public class HourlyAggregatorTests
{
    private static readonly TimeZoneInfo Monterrey = TimeZoneInfo.FindSystemTimeZoneById("America/Monterrey");

    private static readonly IReadOnlyList<Shift> Shifts =
    [
        new Shift { Id = 1, Code = "T1", Name = "Matutino", StartTime = new(6, 0), EndTime = new(14, 0) },
        new Shift { Id = 2, Code = "T2", Name = "Vespertino", StartTime = new(14, 0), EndTime = new(22, 0) },
        new Shift { Id = 3, Code = "T3", Name = "Nocturno", StartTime = new(22, 0), EndTime = new(6, 0) },
    ];

    private static readonly IReadOnlyList<ShiftBreak> Breaks =
    [
        new ShiftBreak { Id = 1, ShiftId = 1, Name = "Comida", StartTime = new(10, 0), EndTime = new(10, 30) },
        new ShiftBreak { Id = 2, ShiftId = 2, Name = "Comida", StartTime = new(18, 0), EndTime = new(18, 30) },
        new ShiftBreak { Id = 3, ShiftId = 3, Name = "Comida", StartTime = new(2, 0), EndTime = new(2, 30) },
    ];

    private static DateTimeOffset Local(int hour, int minute = 0)
        => new(2026, 12, 14, hour, minute, 0, TimeSpan.FromHours(-6));

    private static readonly DateTimeOffset Later = Local(23, 0);

    [Fact]
    public void Compute_FullHourWithoutBreak_AllPlanned()
    {
        var result = HourlyAggregator.Compute(Local(8), Later, Monterrey, Shifts, Breaks, []);
        Assert.Equal(new HourlyTime(3600, 0), result);
    }

    [Fact]
    public void Compute_HourWithLunch_ExcludesLunch()
    {
        var result = HourlyAggregator.Compute(Local(10), Later, Monterrey, Shifts, Breaks, []);
        Assert.Equal(new HourlyTime(1800, 0), result);
    }

    [Fact]
    public void Compute_DowntimeInsideHour_CountsItsSeconds()
    {
        var downtimes = new[] { new DowntimeInterval(Local(8, 10), Local(8, 25)) };
        var result = HourlyAggregator.Compute(Local(8), Later, Monterrey, Shifts, Breaks, downtimes);
        Assert.Equal(new HourlyTime(3600, 900), result);
    }

    [Fact]
    public void Compute_DowntimeDuringLunch_IsNotCounted()
    {
        var downtimes = new[] { new DowntimeInterval(Local(10, 5), Local(10, 20)) };
        var result = HourlyAggregator.Compute(Local(10), Later, Monterrey, Shifts, Breaks, downtimes);
        Assert.Equal(new HourlyTime(1800, 0), result);
    }

    [Fact]
    public void Compute_CurrentHour_CountsOnlyUntilNow()
    {
        var result = HourlyAggregator.Compute(Local(8), Local(8, 20), Monterrey, Shifts, Breaks, []);
        Assert.Equal(new HourlyTime(1200, 0), result);
    }

    [Fact]
    public void Compute_OpenDowntime_CountsUntilNow()
    {
        var downtimes = new[] { new DowntimeInterval(Local(8, 30), null) };
        var result = HourlyAggregator.Compute(Local(8), Local(8, 40), Monterrey, Shifts, Breaks, downtimes);
        Assert.Equal(new HourlyTime(2400, 600), result);
    }

    [Fact]
    public void Compute_DowntimeSpanningTwoHours_CountsOnlyItsPartInThisHour()
    {
        var downtimes = new[] { new DowntimeInterval(Local(7, 50), Local(8, 10)) };
        var result = HourlyAggregator.Compute(Local(8), Later, Monterrey, Shifts, Breaks, downtimes);
        Assert.Equal(new HourlyTime(3600, 600), result);
    }
}