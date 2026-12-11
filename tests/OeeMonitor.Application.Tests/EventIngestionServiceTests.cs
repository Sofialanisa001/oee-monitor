using Microsoft.Extensions.Logging.Abstractions;
using OeeMonitor.Application.Events;
using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Application.Tests;

public class EventIngestionServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 10, 10, 0, 0, TimeSpan.FromHours(-6));

    private static (EventIngestionService Service, FakeEventIngestionStore Store) CreateService()
    {
        var store = new FakeEventIngestionStore();
        store.Machines["PR-03"] = new MachineInfo(7, true);
        store.Products["TAP-28MM"] = 3;
        var service = new EventIngestionService(store, NullLogger<EventIngestionService>.Instance);
        return (service, store);
    }

    private static MachineEventDto Produced(Guid id, string machineCode = "PR-03", int? quantity = 5)
        => new(id, machineCode, Now, MachineEventType.Produced, quantity, null);

    [Fact]
    public async Task IngestAsync_ValidBatch_InsertsAllEvents()
    {
        var (service, store) = CreateService();
        var request = new IngestEventsRequest([Produced(Guid.NewGuid()), Produced(Guid.NewGuid())]);

        var result = await service.IngestAsync(request, CancellationToken.None);

        Assert.Equal(2, result.Inserted);
        Assert.Equal(0, result.Duplicates);
        Assert.Empty(result.Rejected);
        Assert.Equal(2, store.Saved.Count);
    }

    [Fact]
    public async Task IngestAsync_UnknownMachine_RejectsEvent()
    {
        var (service, store) = CreateService();
        var request = new IngestEventsRequest([Produced(Guid.NewGuid(), machineCode: "PR-99")]);

        var result = await service.IngestAsync(request, CancellationToken.None);

        var rejected = Assert.Single(result.Rejected);
        Assert.Equal(0, rejected.Index);
        Assert.Contains("PR-99", rejected.Reason);
        Assert.Empty(store.Saved);
    }

    [Fact]
    public async Task IngestAsync_DuplicateInsideBatch_InsertsOnlyFirst()
    {
        var (service, store) = CreateService();
        var repeatedId = Guid.NewGuid();
        var request = new IngestEventsRequest([Produced(repeatedId), Produced(repeatedId)]);

        var result = await service.IngestAsync(request, CancellationToken.None);
        
        Assert.Equal(1, result.Inserted);
        Assert.Equal(1, result.Duplicates);
        Assert.Single(store.Saved);
    }

    [Fact]
    public async Task IngestAsync_EventAlreadyInDatabase_CountsAsDuplicate()
    {
        var (service, store) = CreateService();
        var existingId = Guid.NewGuid();
        store.ExistingIds.Add(existingId);

        var request = new IngestEventsRequest([Produced(existingId)]);

        var result = await service.IngestAsync(request, CancellationToken.None);

        Assert.Equal(0, result.Inserted);
        Assert.Equal(1, result.Duplicates);
        Assert.Empty(store.Saved);
    }

    [Theory]
    [InlineData(MachineEventType.Produced, null, null)]        
    [InlineData(MachineEventType.Produced, 0, null)]           
    [InlineData(MachineEventType.Started, 5, null)]            
    [InlineData(MachineEventType.ProductChanged, null, null)] 
    [InlineData(MachineEventType.Started, null, "TAP-28MM")]
    public async Task IngestAsync_InvalidFieldsForType_RejectsEvent(MachineEventType type, int? quantity, string? productSku)
    {
        var (service, store) = CreateService();

        var dto = new MachineEventDto(Guid.NewGuid(), "PR-03", Now, type, quantity, productSku);
        
        var request = new IngestEventsRequest([dto]);

        var result = await service.IngestAsync(request, CancellationToken.None);

        Assert.Single(result.Rejected);
        Assert.Empty(store.Saved);
    } 

    [Fact]
    public async Task IngestAsync_ValidEvent_StoresOccurredAtInUtc()
    {
        var (service, store) = CreateService();
        var request = new IngestEventsRequest([Produced(Guid.NewGuid())]);

        await service.IngestAsync(request, CancellationToken.None);

        var saved = Assert.Single(store.Saved);
        Assert.Equal(TimeSpan.Zero, saved.OccurredAt.Offset);
        Assert.Equal(Now, saved.OccurredAt);
    }

    [Fact]
    public async Task IngestAsync_MixedBatch_EveryEventIsCountedOnce()
    {
        var (service, store) = CreateService();
        var existingId = Guid.NewGuid();
        store.ExistingIds.Add(existingId);

        var request = new IngestEventsRequest([
            Produced(Guid.NewGuid()),                        
            Produced(existingId),                            
            Produced(Guid.NewGuid(), machineCode: "PR-99"),
            Produced(Guid.NewGuid(), quantity: null),
        ]);

        var result = await service.IngestAsync(request, CancellationToken.None);

        Assert.Equal(4, result.Received);
        Assert.Equal(1, result.Inserted);
        Assert.Equal(1, result.Duplicates);
        Assert.Equal(2, result.Rejected.Count);

        Assert.Equal(result.Received, result.Inserted + result.Duplicates + result.Rejected.Count);
    }
}