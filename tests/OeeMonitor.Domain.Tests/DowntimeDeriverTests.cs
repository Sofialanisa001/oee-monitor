using System.Runtime.CompilerServices;

using OeeMonitor.Domain.Downtimes;
using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Domain.Tests;

public class DowntimeDeriverTests
{
    private static readonly TimeSpan Threshold = TimeSpan.FromSeconds(120);
    private static DateTimeOffset At(int hour, int minute, int second = 0)
        => new(2026, 12, 12, hour, minute, second, TimeSpan.Zero);

    private static List<(DateTimeOffset, MachineEventType)> MixedEvents() =>
    [
        (At(10, 0), MachineEventType.Started),
        (At(10, 1), MachineEventType.Produced),
        (At(10, 5), MachineEventType.Stopped),
        (At(10, 5, 40), MachineEventType.Started),
        (At(10, 12), MachineEventType.Stopped),
        (At(10, 12, 30), MachineEventType.Stopped),
        (At(10, 20), MachineEventType.Started),
        (At(10, 20, 10), MachineEventType.Started),
        (At(10, 31), MachineEventType.Stopped),
    ];

    [Fact]
    public void Derive_MixedEvents_ReturnsOnlyRealDowntimes()
    {
        var events = MixedEvents();

        var result = DowntimeDeriver.Derive(events, Threshold, now: At(10, 40));

        Assert.Equal(2, result.Count);
        Assert.Equal(new DowntimeInterval(At(10, 12), At(10, 20)), result[0]);
        Assert.Equal(new DowntimeInterval(At(10, 31), null), result[1]);
    }

    [Fact]
    public void Derive_LateEvent_ReturnsSameDowntimes()
    {
        var events = MixedEvents();
        var late = events[4];
        events.RemoveAt(4);
        events.Add(late);

        var result = DowntimeDeriver.Derive(events, Threshold, now: At(10, 40));

        Assert.Equal(2, result.Count);
        Assert.Equal(new DowntimeInterval(At(10, 12), At(10, 20)), result[0]);
        Assert.Equal(new DowntimeInterval(At(10, 31), null), result[1]);
    }

    [Fact]
    public void Derive_OpenStopUnderThreshold_ReturnsNothingYet()
    {
        var events = new List<(DateTimeOffset, MachineEventType)>
        {
            (At(10, 0), MachineEventType.Started),
            (At(10, 30), MachineEventType.Stopped),
        };

        var result = DowntimeDeriver.Derive(events, Threshold, now: At(10, 31));

        Assert.Empty(result);
    }

    [Fact]
    public void Derive_StopAcrossShiftChange_ReturnsSingleInterval()
    {
        var events = new List<(DateTimeOffset, MachineEventType)>
        {
            (At(22, 0), MachineEventType.Started),
            (At(22, 50), MachineEventType.Stopped),
            (At(23, 20), MachineEventType.Started),
        };

        var result = DowntimeDeriver.Derive(events, Threshold, now: At(23, 30));

        var downtime = Assert.Single(result);
        Assert.Equal(new DowntimeInterval(At(22, 50), At(23, 20)), downtime);
    }

    [Fact]
    public void Derive_ThresholdLessThanZero_ThrowsArgumentOutOfRangeException()
    {
        var events = new List<(DateTimeOffset, MachineEventType)>
        {
            (At(22, 0), MachineEventType.Started),
            (At(22, 50), MachineEventType.Stopped),
            (At(23, 20), MachineEventType.Started),
        };

        var negativeThreshold = TimeSpan.FromMinutes(-1);

        var ex = Assert.Throws<ArgumentOutOfRangeException>(() =>
            DowntimeDeriver.Derive(events, negativeThreshold, now: At(23, 30)));

        Assert.Equal("minorStopThreshold", ex.ParamName);
    }

    [Fact]
    public void Derive_EmptyEventsList_ReturnsEmptyList()
    {
        var events = new List<(DateTimeOffset, MachineEventType)>();

        var result = DowntimeDeriver.Derive(events, Threshold, now: At(10, 5));

        Assert.Empty(result);
    }
}