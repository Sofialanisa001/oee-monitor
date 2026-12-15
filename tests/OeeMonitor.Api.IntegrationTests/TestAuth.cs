using System.Net.Http.Headers;
using System.Net.Http.Json;

using OeeMonitor.Application.Auth;

namespace OeeMonitor.Api.IntegrationTests;

internal static class TestAuth
{
    public const string Operator = "operador";
    public const string Supervisor = "supervisor";

    public static async Task<HttpClient> CreateClientAsAsync(this OeeApiFactory factory, string username)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest(username, $"{username}-demo-2026"));
        response.EnsureSuccessStatusCode();

        var token = await response.Content.ReadFromJsonAsync<AccessToken>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.Token);
        return client;
    }
}
