using System.Net;
using System.Net.Http.Json;
using Eventos.IntegrationTests.Infrastructure;

namespace Eventos.IntegrationTests;

public class VenuesEndpointsTests : IClassFixture<EventosApiFactory>
{
    private readonly EventosApiFactory _factory;

    public VenuesEndpointsTests(EventosApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Listar_RetornaVenuesSeed()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("venues/listarVenues");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var venues = await response.Content.ReadFromJsonAsync<List<VenueDto>>();
        Assert.NotNull(venues);
        Assert.Contains(venues, v => v.Id == 1 && v.Nombre == "Auditorio Central");
    }

    private sealed record VenueDto(int Id, string Nombre, int Capacidad, string Ciudad);
}
