using System.Net;
using System.Net.Http.Json;

using Microsoft.EntityFrameworkCore;

using OeeMonitor.Application.Downtimes;
using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Api.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class DowntimeClassificationTests
{
    private readonly OeeApiFactory _factory;

    public DowntimeClassificationTests(OeeApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Classify_WithoutToken_ReturnsUnauthorized()
    {
        var id = await CreateDowntimeAsync();
        var client = _factory.CreateClient();

        var response = await client.PatchAsJsonAsync($"/api/downtimes/{id}/reason", new ClassifyDowntimeRequest("AVR-MEC"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Operator_CanClassify_ButCannotReclassify()
    {
        var id = await CreateDowntimeAsync();
        var client = await _factory.CreateClientAsAsync(TestAuth.Operator);

        var first = await client.PatchAsJsonAsync($"/api/downtimes/{id}/reason", new ClassifyDowntimeRequest("AVR-MEC"));
        var second = await client.PatchAsJsonAsync($"/api/downtimes/{id}/reason", new ClassifyDowntimeRequest("SIN-MAT"));

        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, second.StatusCode);

        var saved = await LoadAsync(id);
        Assert.Equal(1, saved.ReasonId);
        Assert.Equal(1, saved.ClassifiedByUserId);
        Assert.NotNull(saved.ClassifiedAt);
    }

    [Fact]
    public async Task Supervisor_CanReclassify()
    {
        var id = await CreateDowntimeAsync();
        var operatorClient = await _factory.CreateClientAsAsync(TestAuth.Operator);
        var supervisorClient = await _factory.CreateClientAsAsync(TestAuth.Supervisor);

        await operatorClient.PatchAsJsonAsync($"/api/downtimes/{id}/reason", new ClassifyDowntimeRequest("AVR-MEC"));
        var response = await supervisorClient.PatchAsJsonAsync($"/api/downtimes/{id}/reason", new ClassifyDowntimeRequest("SIN-MAT"));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var saved = await LoadAsync(id);
        Assert.Equal(4, saved.ReasonId);
        Assert.Equal(2, saved.ClassifiedByUserId);
    }

    [Theory]
    [InlineData("NO-EXISTE", HttpStatusCode.BadRequest)]
    [InlineData(" ", HttpStatusCode.BadRequest)]
    public async Task Classify_WithInvalidReason_ReturnsBadRequest(string reasonCode, HttpStatusCode expected)
    {
        var id = await CreateDowntimeAsync();
        var client = await _factory.CreateClientAsAsync(TestAuth.Supervisor);

        var response = await client.PatchAsJsonAsync($"/api/downtimes/{id}/reason", new ClassifyDowntimeRequest(reasonCode));

        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task Classify_UnknownDowntime_ReturnsNotFound()
    {
        var client = await _factory.CreateClientAsAsync(TestAuth.Supervisor);

        var response = await client.PatchAsJsonAsync("/api/downtimes/999999/reason", new ClassifyDowntimeRequest("AVR-MEC"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task List_ShowsDowntimeWithItsReason()
    {
        var startedAt = new DateTimeOffset(2026, 12, 1, 15, 0, 0, TimeSpan.Zero);
        var id = await CreateDowntimeAsync(startedAt);
        var client = await _factory.CreateClientAsAsync(TestAuth.Supervisor);
        await client.PatchAsJsonAsync($"/api/downtimes/{id}/reason", new ClassifyDowntimeRequest("CAM-MOL"));

        var items = await client.GetFromJsonAsync<List<DowntimeItem>>("/api/downtimes?date=2026-12-01");

        var item = Assert.Single(items!, d => d.Id == id);
        Assert.Equal("PR-01", item.MachineCode);
        Assert.Equal("CAM-MOL", item.ReasonCode);
    }

    private async Task<long> CreateDowntimeAsync(DateTimeOffset? startedAt = null)
    {
        var start = startedAt ?? DateTimeOffset.UtcNow.AddMinutes(-Random.Shared.Next(10_000, 1_000_000));
        var downtime = new Downtime { MachineId = 1, StartedAt = start, EndedAt = start.AddMinutes(5) };

        await _factory.SeedAsync(db =>
        {
            db.Downtimes.Add(downtime);
            return Task.CompletedTask;
        });

        return downtime.Id;
    }

    private async Task<Downtime> LoadAsync(long id)
    {
        Downtime? downtime = null;
        await _factory.SeedAsync(async db =>
            downtime = await db.Downtimes.AsNoTracking().SingleAsync(d => d.Id == id));
        return downtime!;
    }
}
