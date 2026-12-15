using OeeMonitor.Application.Events;
using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Api.Demo;

public sealed class DemoMachine
{
    // probabilidades por segundo: arranca en ~100 s, se descompone cada ~8 min
    private const double StartChance = 0.01;
    private const double BreakdownChance = 0.002;
    private const double RejectChance = 0.05;

    public string Code { get; }
    public bool IsRunning { get; private set; }

    public DemoMachine(string code)
    {
        Code = code;
    }

    public MachineEventDto Start(DateTimeOffset now)
    {
        IsRunning = true;
        return CreateEvent(now, MachineEventType.Started);
    }

    public List<MachineEventDto> Tick(DateTimeOffset now, Random random)
    {
        var events = new List<MachineEventDto>();

        if (!IsRunning)
        {
            if (random.NextDouble() < StartChance)
            {
                events.Add(Start(now));
            }
            return events;
        }

        if (random.NextDouble() < BreakdownChance)
        {
            IsRunning = false;
            events.Add(CreateEvent(now, MachineEventType.Stopped));
            return events;
        }

        events.Add(CreateEvent(now, MachineEventType.Produced, quantity: random.Next(1, 6)));

        if (random.NextDouble() < RejectChance)
        {
            events.Add(CreateEvent(now, MachineEventType.Rejected, quantity: 1));
        }

        return events;
    }

    private MachineEventDto CreateEvent(DateTimeOffset now, MachineEventType type, int? quantity = null)
        => new(Guid.NewGuid(), Code, now, type, quantity, null);
}