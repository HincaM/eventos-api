using Eventos.Application.Interfaces.Repositories;
using Eventos.Domain.Entities;
using Eventos.Domain.Enums;
using Eventos.Domain.Errors;
using Eventos.Domain.Services;
using Eventos.Infrastructure.Services;
using Eventos.Tests.Common;
using NSubstitute;
using Xunit;

namespace Eventos.Tests.Infrastructure;

public class EventoServiceTests
{
    private static readonly DateTime Ahora = new(2026, 6, 20, 10, 0, 0);
    private readonly IEventoRepository _eventoRepository = Substitute.For<IEventoRepository>();
    private readonly IVenueRepository _venueRepository = Substitute.For<IVenueRepository>();
    private readonly IReservaRepository _reservaRepository = Substitute.For<IReservaRepository>();
    private readonly EventoService _service;

    public EventoServiceTests()
    {
        _service = new EventoService(
            _eventoRepository, _venueRepository, _reservaRepository,
            new FakeDateTimeProvider(Ahora), new EventoSolapamientoService());
    }

    private static Venue Venue(int capacidad = 200) => new(1, "Auditorio Central", capacidad, "Bogota");

    [Fact]
    public async Task CrearAsync_ConVenueInexistente_DevuelveError()
    {
        _venueRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns((Venue?)null);

        var resultado = await _service.CrearAsync(
            "Titulo del evento", "Descripcion suficientemente larga.", 1, 50,
            Ahora.AddDays(1), Ahora.AddDays(1).AddHours(2), 50, TipoEvento.Conferencia, CancellationToken.None);

        Assert.True(resultado.IsError);
        Assert.Equal(DomainErrors.Venue.NoEncontrado, resultado.FirstError);
    }

    [Fact]
    public async Task CrearAsync_ConSolapamientoDeVenue_DevuelveError_RN02()
    {
        _venueRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(Venue());
        var existente = new Evento(
            Guid.NewGuid(), "Otro evento", "Descripcion suficientemente larga.", 1, 50,
            Ahora.AddDays(1), Ahora.AddDays(1).AddHours(3), 50, TipoEvento.Taller, EstadoEvento.Activo);
        _eventoRepository.GetActivosPorVenueAsync(1, Arg.Any<CancellationToken>()).Returns([existente]);

        var resultado = await _service.CrearAsync(
            "Titulo del evento", "Descripcion suficientemente larga.", 1, 50,
            Ahora.AddDays(1).AddHours(1), Ahora.AddDays(1).AddHours(4), 50, TipoEvento.Conferencia, CancellationToken.None);

        Assert.True(resultado.IsError);
        Assert.Equal(DomainErrors.Evento.SolapamientoDeVenue, resultado.FirstError);
    }

    [Fact]
    public async Task CrearAsync_ConDatosValidos_CreaElEventoYLoPersiste()
    {
        _venueRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(Venue());
        _eventoRepository.GetActivosPorVenueAsync(1, Arg.Any<CancellationToken>()).Returns([]);

        var resultado = await _service.CrearAsync(
            "Titulo del evento", "Descripcion suficientemente larga.", 1, 50,
            Ahora.AddDays(1), Ahora.AddDays(1).AddHours(2), 50, TipoEvento.Conferencia, CancellationToken.None);

        Assert.False(resultado.IsError);
        Assert.Equal("Titulo del evento", resultado.Value.Titulo);
        Assert.Equal("Activo", resultado.Value.Estado);
        await _eventoRepository.Received(1).AddAsync(Arg.Any<Evento>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ObtenerReporteOcupacionAsync_ConEventoInexistente_DevuelveError()
    {
        _eventoRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Evento?)null);

        var resultado = await _service.ObtenerReporteOcupacionAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.True(resultado.IsError);
        Assert.Equal(DomainErrors.Evento.NoEncontrado, resultado.FirstError);
    }

    [Fact]
    public async Task ObtenerReporteOcupacionAsync_CalculaOcupacionEIngresosCorrectamente_RF06()
    {
        var evento = new Evento(
            Guid.NewGuid(), "Evento", "Descripcion suficientemente larga.", 1, 100,
            Ahora.AddDays(1), Ahora.AddDays(1).AddHours(2), 20, TipoEvento.Concierto, EstadoEvento.Activo);
        _eventoRepository.GetByIdAsync(evento.Id, Arg.Any<CancellationToken>()).Returns(evento);
        _reservaRepository.GetCantidadConfirmadaAsync(evento.Id, Arg.Any<CancellationToken>()).Returns(30);
        _reservaRepository.GetCantidadOcupadaAsync(evento.Id, Arg.Any<CancellationToken>()).Returns(40);

        var resultado = await _service.ObtenerReporteOcupacionAsync(evento.Id, CancellationToken.None);

        Assert.False(resultado.IsError);
        Assert.Equal(30, resultado.Value.EntradasVendidas);
        Assert.Equal(60, resultado.Value.EntradasDisponibles);
        Assert.Equal(30m, resultado.Value.PorcentajeOcupacion);
        Assert.Equal(600m, resultado.Value.Ingresos);
        Assert.Equal("Activo", resultado.Value.Estado);
    }
}
