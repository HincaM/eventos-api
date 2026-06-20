using System.Net;
using System.Net.Http.Json;
using Eventos.IntegrationTests.Infrastructure;

namespace Eventos.IntegrationTests;

public class EventosEndpointsTests : IClassFixture<EventosApiFactory>
{
    private readonly EventosApiFactory _factory;

    public EventosEndpointsTests(EventosApiFactory factory) => _factory = factory;

    private static object CrearEventoPayload(int venueId, int capacidadMaxima, DateTime fechaInicio, decimal precio = 50) => new
    {
        titulo = "Conferencia de Tecnologia",
        descripcion = "Una conferencia sobre tecnologia y negocios",
        venueId,
        capacidadMaxima,
        fechaInicio,
        fechaFin = fechaInicio.AddHours(4),
        precio,
        tipo = "Conferencia"
    };

    private static DateTime ProximoMartes(int semanasAdelante) =>
        DateTime.Today.AddDays(((int)DayOfWeek.Tuesday - (int)DateTime.Today.DayOfWeek + 7) % 7 + 7 * semanasAdelante).AddHours(10);

    [Fact]
    public async Task Crear_ConDatosValidos_Retorna200()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var payload = CrearEventoPayload(venueId: 1, capacidadMaxima: 100, fechaInicio: ProximoMartes(1));

        var response = await client.PostAsJsonAsync("eventos/crearEvento", payload);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var evento = await response.Content.ReadFromJsonAsync<EventoDto>();
        Assert.Equal("Activo", evento!.Estado);
        Assert.NotEqual(Guid.Empty, evento.Id);
    }

    [Fact]
    public async Task Crear_SinAuth_Retorna401()
    {
        var client = _factory.CreateClient();
        var payload = CrearEventoPayload(venueId: 1, capacidadMaxima: 100, fechaInicio: ProximoMartes(2));

        var response = await client.PostAsJsonAsync("eventos/crearEvento", payload);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Crear_ConCapacidadMayorAVenue_Retorna400()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var payload = CrearEventoPayload(venueId: 2, capacidadMaxima: 999, fechaInicio: ProximoMartes(3));

        var response = await client.PostAsJsonAsync("eventos/crearEvento", payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Crear_ConFechaPasada_Retorna400()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var payload = CrearEventoPayload(venueId: 1, capacidadMaxima: 10, fechaInicio: DateTime.Today.AddDays(-1));

        var response = await client.PostAsJsonAsync("eventos/crearEvento", payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Crear_ConVenueInexistente_Retorna404()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var payload = CrearEventoPayload(venueId: 999, capacidadMaxima: 10, fechaInicio: ProximoMartes(4));

        var response = await client.PostAsJsonAsync("eventos/crearEvento", payload);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Listar_RetornaEventoCreado()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var payload = CrearEventoPayload(venueId: 3, capacidadMaxima: 100, fechaInicio: ProximoMartes(5));
        var creado = await client.PostAsJsonAsync("eventos/crearEvento", payload);
        var evento = await creado.Content.ReadFromJsonAsync<EventoDto>();

        var response = await client.GetAsync("eventos/listarEventos?venueId=3");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var eventos = await response.Content.ReadFromJsonAsync<List<EventoDto>>();
        Assert.Contains(eventos!, e => e.Id == evento!.Id);
    }

    [Fact]
    public async Task ReporteOcupacion_EventoExistente_Retorna200()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var payload = CrearEventoPayload(venueId: 1, capacidadMaxima: 100, fechaInicio: ProximoMartes(6));
        var creado = await client.PostAsJsonAsync("eventos/crearEvento", payload);
        var evento = await creado.Content.ReadFromJsonAsync<EventoDto>();

        var response = await client.GetAsync($"eventos/reporte-ocupacion/{evento!.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ReporteOcupacion_EventoInexistente_Retorna404()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();

        var response = await client.GetAsync($"eventos/reporte-ocupacion/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ReporteOcupacion_SinAuth_Retorna401()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync($"eventos/reporte-ocupacion/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private sealed record EventoDto(
        Guid Id, string Titulo, string Descripcion, int VenueId, int CapacidadMaxima,
        DateTime FechaInicio, DateTime FechaFin, decimal Precio, string Tipo, string Estado);
}
