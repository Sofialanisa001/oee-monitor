using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

using OeeMonitor.Application.Events;
using OeeMonitor.Application.Reports;
using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Api.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class EventIngestionTests
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly OeeApiFactory _factory;

    public EventIngestionTests(OeeApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task SendingTheSameBatchTwice_InsertsOnlyOnce()
    {
        var client = _factory.CreateClient();
        var now = DateTimeOffset.UtcNow;
        var batch = new IngestEventsRequest(
        [
            new MachineEventDto(Guid.NewGuid(), "PR-02", now, MachineEventType.Started, null, null),
            new MachineEventDto(Guid.NewGuid(), "PR-02", now.AddSeconds(1), MachineEventType.Produced, 3, null)
        ]);

        var first = await PostAsync(client, batch);
        var second = await PostAsync(client, batch);

        Assert.Equal(2, first.Inserted);
        Assert.Equal(0, second.Inserted);
        Assert.Equal(2, second.Duplicates);
    }

    [Fact]
    public async Task UnknownMachine_IsRejectedWithoutFailingTheBatch()
    {
        var client = _factory.CreateClient();
        var now = DateTimeOffset.UtcNow;
        var batch = new IngestEventsRequest(
        [
            new MachineEventDto(Guid.NewGuid(), "PR-03", now, MachineEventType.Started, null, null),
            new MachineEventDto(Guid.NewGuid(), "PR-99", now, MachineEventType.Started, null, null)
        ]);

        var result = await PostAsync(client, batch);

        Assert.Equal(1, result.Inserted);
        var rejected = Assert.Single(result.Rejected);
        Assert.Equal(1, rejected.Index);
    }

    [Fact]
    public async Task LiveOee_CountsWhatJustArrived()
    {
        var client = _factory.CreateClient();
        var now = DateTimeOffset.UtcNow;
        var batch = new IngestEventsRequest(
        [
            new MachineEventDto(Guid.NewGuid(), "PR-05", now.AddMinutes(-2), MachineEventType.Started, null, null),
            new MachineEventDto(Guid.NewGuid(), "PR-05", now.AddMinutes(-1), MachineEventType.Produced, 7, null),
            new MachineEventDto(Guid.NewGuid(), "PR-05", now.AddMinutes(-1), MachineEventType.Rejected, 2, null)
        ]);
        await PostAsync(client, batch);

        var live = await client.GetFromJsonAsync<List<OeeReport>>("/api/reports/oee/live?minutes=5", Json);

        var pr05 = Assert.Single(live!, r => r.MachineCode == "PR-05");
        Assert.True(pr05.TotalCount >= 7);
        Assert.True(pr05.BadCount >= 2);
    }

    [Fact]
    public async Task LiveOee_RejectsWindowsLongerThanAnHour()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/reports/oee/live?minutes=90");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task EmptyBatch_ReturnsProblemDetails()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/events/batch", new IngestEventsRequest([]), Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    private static async Task<IngestEventsResult> PostAsync(HttpClient client, IngestEventsRequest batch)
    {
        var response = await client.PostAsJsonAsync("/api/events/batch", batch, Json);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<IngestEventsResult>(Json))!;
    }
}
