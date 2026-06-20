using System.Net;
using System.Net.Http.Json;
using Eventos.IntegrationTests.Infrastructure;

namespace Eventos.IntegrationTests;

public class AuthEndpointsTests : IClassFixture<EventosApiFactory>
{
    private readonly EventosApiFactory _factory;

    public AuthEndpointsTests(EventosApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Login_ConCredencialesValidas_RetornaToken()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("auth/login", new { username = "admin", password = "Admin123!" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        Assert.Equal("admin", body!.Username);
        Assert.False(string.IsNullOrWhiteSpace(body.Token));
    }

    [Fact]
    public async Task Login_ConCredencialesInvalidas_Retorna401()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("auth/login", new { username = "admin", password = "incorrecta" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_SinUsername_Retorna400()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("auth/login", new { username = "", password = "Admin123!" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private sealed record LoginResponseDto(string Username, string Token, DateTime ExpiraEn);
}
