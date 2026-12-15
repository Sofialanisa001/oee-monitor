using OeeMonitor.Simulator.Contracts;

namespace OeeMonitor.Simulator;

public sealed class SimulatedMachine
{
    // probabilidades por segundo
    private const double StartChance = 0.01;
    private const double BreakdownChance = 0.002;
    private const double RejectChance = 0.05;

    public string Code { get; }
    public bool IsRunning { get; private set; }

    public SimulatedMachine(string code)
    {
        Code = code;
    }

    public List<MachineEventDto> Tick(DateTimeOffset now, Random random)
    {
        var events = new List<MachineEventDto>();

        if (!IsRunning)
        {
            if (random.NextDouble() < StartChance)
            {
                IsRunning = true;
                events.Add(CreateEvent(now, MachineEventType.Started));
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