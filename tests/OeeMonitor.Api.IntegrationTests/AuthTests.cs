using System.Net;
using System.Net.Http.Json;

using OeeMonitor.Application.Auth;

namespace OeeMonitor.Api.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class AuthTests
{
    private readonly OeeApiFactory _factory;

    public AuthTests(OeeApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest("supervisor", "supervisor-demo-2026"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var token = await response.Content.ReadFromJsonAsync<AccessToken>();
        Assert.False(string.IsNullOrWhiteSpace(token!.Token));
    }

    [Theory]
    [InlineData("supervisor", "contraseña-mala")]
    [InlineData("nadie", "supervisor-demo-2026")]
    public async Task Login_WithInvalidCredentials_ReturnsSameUnauthorized(string username, string password)
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(username, password));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Me_WithoutToken_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_WithToken_ReturnsUserAndRole()
    {
        var client = await _factory.CreateClientAsAsync(TestAuth.Operator);

        var me = await client.GetFromJsonAsync<Dictionary<string, string>>("/api/auth/me");

        Assert.Equal("operador", me!["username"]);
        Assert.Equal("Operator", me["role"]);
    }
}
