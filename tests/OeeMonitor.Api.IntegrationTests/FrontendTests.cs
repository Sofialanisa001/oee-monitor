using System.Net;
using System.Net.Http.Json;

using OeeMonitor.Application.Downtimes;

namespace OeeMonitor.Api.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class FrontendTests
{
    private readonly OeeApiFactory _factory;

    public FrontendTests(OeeApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Root_ServesTheDashboard()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("OEE Monitor", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Reasons_ListsTheActiveOnes()
    {
        var client = _factory.CreateClient();

        var reasons = await client.GetFromJsonAsync<List<ReasonItem>>("/api/downtimes/reasons");

        Assert.Equal(5, reasons!.Count);
        Assert.Contains(reasons, r => r.Code == "CAM-MOL" && r.IsPlanned);
    }
}
