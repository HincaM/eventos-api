using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Eventos.IntegrationTests.Infrastructure;

public static class AuthHelper
{
    private const string AdminUsername = "admin";
    private const string AdminPassword = "Admin123!";

    public static async Task<HttpClient> CreateAuthenticatedClientAsync(this EventosApiFactory factory)
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("auth/login", new { username = AdminUsername, password = AdminPassword });
        response.EnsureSuccessStatusCode();

        var login = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);

        return client;
    }

    private sealed record LoginResponseDto(string Username, string Token, DateTime ExpiraEn);
}
