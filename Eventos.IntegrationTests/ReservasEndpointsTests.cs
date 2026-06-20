using System.Net;
using System.Net.Http.Json;
using Eventos.IntegrationTests.Infrastructure;

namespace Eventos.IntegrationTests;

public class ReservasEndpointsTests : IClassFixture<EventosApiFactory>
{
    private readonly EventosApiFactory _factory;

    public ReservasEndpointsTests(EventosApiFactory factory) => _factory = factory;

    private static DateTime ProximoMartes(int semanasAdelante) =>
        DateTime.Today.AddDays(((int)DayOfWeek.Tuesday - (int)DateTime.Today.DayOfWeek + 7) % 7 + 7 * semanasAdelante).AddHours(10);

    private static async Task<Guid> CrearEventoAsync(HttpClient authClient, int venueId, DateTime fechaInicio)
    {
        var payload = new
        {
            titulo = "Conferencia de Tecnologia",
            descripcion = "Una conferencia sobre tecnologia y negocios",
            venueId,
            capacidadMaxima = 50,
            fechaInicio,
            fechaFin = fechaInicio.AddHours(4),
            precio = 50,
            tipo = "Conferencia"
        };

        var response = await authClient.PostAsJsonAsync("eventos/crearEvento", payload);
        response.EnsureSuccessStatusCode();
        var evento = await response.Content.ReadFromJsonAsync<EventoDto>();
        return evento!.Id;
    }

    private static async Task<ReservaDto> ReservarAsync(HttpClient client, Guid eventoId, int cantidad = 2)
    {
        var response = await client.PostAsJsonAsync("reservas/reservar-entrada", new
        {
            eventoId,
            cantidad,
            nombreComprador = "Juan Perez",
            emailComprador = "juan@example.com"
        });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ReservaDto>())!;
    }

    [Fact]
    public async Task ReservarEntrada_ConDatosValidos_Retorna200()
    {
        var authClient = await _factory.CreateAuthenticatedClientAsync();
        var eventoId = await CrearEventoAsync(authClient, venueId: 1, ProximoMartes(7));
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("reservas/reservar-entrada", new
        {
            eventoId,
            cantidad = 2,
            nombreComprador = "Juan Perez",
            emailComprador = "juan@example.com"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var reserva = await response.Content.ReadFromJsonAsync<ReservaDto>();
        Assert.Equal("PendientePago", reserva!.Estado);
    }

    [Fact]
    public async Task ReservarEntrada_EventoInexistente_Retorna404()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("reservas/reservar-entrada", new
        {
            eventoId = Guid.NewGuid(),
            cantidad = 1,
            nombreComprador = "Juan Perez",
            emailComprador = "juan@example.com"
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ReservarEntrada_CantidadInvalida_Retorna400()
    {
        var authClient = await _factory.CreateAuthenticatedClientAsync();
        var eventoId = await CrearEventoAsync(authClient, venueId: 2, ProximoMartes(8));
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("reservas/reservar-entrada", new
        {
            eventoId,
            cantidad = 0,
            nombreComprador = "Juan Perez",
            emailComprador = "juan@example.com"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ReservarEntrada_ConMenosDeUnaHoraParaInicio_Retorna400()
    {
        var authClient = await _factory.CreateAuthenticatedClientAsync();
        var eventoId = await CrearEventoAsync(authClient, venueId: 3, DateTime.Now.AddMinutes(30));
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("reservas/reservar-entrada", new
        {
            eventoId,
            cantidad = 1,
            nombreComprador = "Juan Perez",
            emailComprador = "juan@example.com"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ConfirmarPago_ConDatosValidos_Retorna200()
    {
        var authClient = await _factory.CreateAuthenticatedClientAsync();
        var eventoId = await CrearEventoAsync(authClient, venueId: 1, ProximoMartes(9));
        var reserva = await ReservarAsync(authClient, eventoId);

        var response = await authClient.PatchAsync($"reservas/confirmar-pago/{reserva.Id}", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var confirmada = await response.Content.ReadFromJsonAsync<ReservaDto>();
        Assert.Equal("Confirmada", confirmada!.Estado);
        Assert.False(string.IsNullOrWhiteSpace(confirmada.CodigoReserva));
    }

    [Fact]
    public async Task ConfirmarPago_NoEncontrada_Retorna404()
    {
        var authClient = await _factory.CreateAuthenticatedClientAsync();

        var response = await authClient.PatchAsync($"reservas/confirmar-pago/{Guid.NewGuid()}", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ConfirmarPago_SinAuth_Retorna401()
    {
        var client = _factory.CreateClient();

        var response = await client.PatchAsync($"reservas/confirmar-pago/{Guid.NewGuid()}", null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ConfirmarPago_YaConfirmada_Retorna400()
    {
        var authClient = await _factory.CreateAuthenticatedClientAsync();
        var eventoId = await CrearEventoAsync(authClient, venueId: 2, ProximoMartes(10));
        var reserva = await ReservarAsync(authClient, eventoId);
        await authClient.PatchAsync($"reservas/confirmar-pago/{reserva.Id}", null);

        var response = await authClient.PatchAsync($"reservas/confirmar-pago/{reserva.Id}", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Cancelar_ConDatosValidos_Retorna200()
    {
        var authClient = await _factory.CreateAuthenticatedClientAsync();
        var eventoId = await CrearEventoAsync(authClient, venueId: 3, ProximoMartes(11));
        var reserva = await ReservarAsync(authClient, eventoId);
        var client = _factory.CreateClient();

        var response = await client.PatchAsync($"reservas/cancelar/{reserva.Id}", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var cancelada = await response.Content.ReadFromJsonAsync<ReservaDto>();
        Assert.Equal("Cancelada", cancelada!.Estado);
    }

    [Fact]
    public async Task Cancelar_NoEncontrada_Retorna404()
    {
        var client = _factory.CreateClient();

        var response = await client.PatchAsync($"reservas/cancelar/{Guid.NewGuid()}", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Cancelar_YaCancelada_Retorna400()
    {
        var authClient = await _factory.CreateAuthenticatedClientAsync();
        var eventoId = await CrearEventoAsync(authClient, venueId: 1, ProximoMartes(12));
        var reserva = await ReservarAsync(authClient, eventoId);
        var client = _factory.CreateClient();
        await client.PatchAsync($"reservas/cancelar/{reserva.Id}", null);

        var response = await client.PatchAsync($"reservas/cancelar/{reserva.Id}", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Listar_ConAuth_Retorna200()
    {
        var authClient = await _factory.CreateAuthenticatedClientAsync();

        var response = await authClient.GetAsync("reservas/listarReservas");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Listar_SinAuth_Retorna401()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("reservas/listarReservas");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private sealed record EventoDto(Guid Id, string Titulo, string Estado);

    private sealed record ReservaDto(
        Guid Id, Guid EventoId, int Cantidad, string NombreComprador, string EmailComprador,
        string Estado, string? CodigoReserva, DateTime FechaReserva, DateTime? FechaCancelacion);
}
