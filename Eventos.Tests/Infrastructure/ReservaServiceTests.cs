using Eventos.Application.Interfaces.Repositories;
using Eventos.Application.Interfaces.Services;
using Eventos.Domain.Entities;
using Eventos.Domain.Enums;
using Eventos.Domain.Errors;
using Eventos.Infrastructure.Services;
using Eventos.Tests.Common;
using NSubstitute;
using Xunit;

namespace Eventos.Tests.Infrastructure;

public class ReservaServiceTests
{
    private static readonly DateTime Ahora = new(2026, 6, 20, 10, 0, 0);
    private readonly IReservaRepository _reservaRepository = Substitute.For<IReservaRepository>();
    private readonly IEventoRepository _eventoRepository = Substitute.For<IEventoRepository>();
    private readonly ICodigoReservaGenerator _codigoGenerator = Substitute.For<ICodigoReservaGenerator>();
    private readonly ReservaService _service;

    public ReservaServiceTests()
    {
        _service = new ReservaService(
            _reservaRepository, _eventoRepository, _codigoGenerator, new FakeDateTimeProvider(Ahora));
        _codigoGenerator.GenerarCodigo().Returns("EV-000001");
    }

    private static Evento CrearEvento(DateTime fechaInicio, EstadoEvento estado = EstadoEvento.Activo) =>
        new(Guid.NewGuid(), "Evento", "Descripcion suficientemente larga.", 1, 100,
            fechaInicio, fechaInicio.AddHours(2), 50, TipoEvento.Conferencia, estado);

    private static Reserva CrearReserva(Guid eventoId, EstadoReserva estado) =>
        new(Guid.NewGuid(), eventoId, 2, "Juan Perez", "juan@test.com", estado, Ahora);

    [Fact]
    public async Task ReservarAsync_ConEventoInexistente_DevuelveError()
    {
        _eventoRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Evento?)null);

        var resultado = await _service.ReservarAsync(Guid.NewGuid(), 2, "Juan", "juan@test.com", CancellationToken.None);

        Assert.Equal(DomainErrors.Evento.NoEncontrado, resultado.FirstError);
    }

    [Fact]
    public async Task ReservarAsync_ConEventoNoActivo_DevuelveError()
    {
        var evento = CrearEvento(Ahora.AddDays(-2), EstadoEvento.Cancelado);
        _eventoRepository.GetByIdAsync(evento.Id, Arg.Any<CancellationToken>()).Returns(evento);

        var resultado = await _service.ReservarAsync(evento.Id, 2, "Juan", "juan@test.com", CancellationToken.None);

        Assert.Equal(DomainErrors.Evento.NoActivo, resultado.FirstError);
    }

    [Fact]
    public async Task ReservarAsync_ConDatosValidos_CreaReservaPendienteDePago_RF03()
    {
        var evento = CrearEvento(Ahora.AddDays(2));
        _eventoRepository.GetByIdAsync(evento.Id, Arg.Any<CancellationToken>()).Returns(evento);

        var resultado = await _service.ReservarAsync(evento.Id, 3, "Juan Perez", "juan@test.com", CancellationToken.None);

        Assert.False(resultado.IsError);
        Assert.Equal("PendientePago", resultado.Value.Estado);
        Assert.Equal(3, resultado.Value.Cantidad);
        await _reservaRepository.Received(1).AddAsync(Arg.Any<Reserva>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ConfirmarPagoAsync_ConReservaInexistente_DevuelveError()
    {
        _reservaRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Reserva?)null);

        var resultado = await _service.ConfirmarPagoAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(DomainErrors.Reserva.NoEncontrada, resultado.FirstError);
    }

    [Fact]
    public async Task ConfirmarPagoAsync_ConReservaYaConfirmada_DevuelveError_RF04()
    {
        var reserva = CrearReserva(Guid.NewGuid(), EstadoReserva.Confirmada);
        _reservaRepository.GetByIdAsync(reserva.Id, Arg.Any<CancellationToken>()).Returns(reserva);

        var resultado = await _service.ConfirmarPagoAsync(reserva.Id, CancellationToken.None);

        Assert.Equal(DomainErrors.Reserva.NoSePuedeConfirmar, resultado.FirstError);
    }

    [Fact]
    public async Task ConfirmarPagoAsync_ConReservaCancelada_DevuelveError_RF04()
    {
        var reserva = CrearReserva(Guid.NewGuid(), EstadoReserva.Cancelada);
        _reservaRepository.GetByIdAsync(reserva.Id, Arg.Any<CancellationToken>()).Returns(reserva);

        var resultado = await _service.ConfirmarPagoAsync(reserva.Id, CancellationToken.None);

        Assert.Equal(DomainErrors.Reserva.NoSePuedeConfirmar, resultado.FirstError);
    }

    [Fact]
    public async Task ConfirmarPagoAsync_ConReservaPendiente_GeneraCodigoYConfirma_RF04()
    {
        var reserva = CrearReserva(Guid.NewGuid(), EstadoReserva.PendientePago);
        _reservaRepository.GetByIdAsync(reserva.Id, Arg.Any<CancellationToken>()).Returns(reserva);
        _reservaRepository.ExistsCodigoReservaAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(false);

        var resultado = await _service.ConfirmarPagoAsync(reserva.Id, CancellationToken.None);

        Assert.False(resultado.IsError);
        Assert.Equal("Confirmada", resultado.Value.Estado);
        Assert.Matches(@"^EV-\d{6}$", resultado.Value.CodigoReserva!);
        await _reservaRepository.Received(1).UpdateAsync(reserva, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ConfirmarPagoAsync_SiElCodigoYaExiste_GeneraOtroHastaEncontrarUnoUnico()
    {
        var reserva = CrearReserva(Guid.NewGuid(), EstadoReserva.PendientePago);
        _reservaRepository.GetByIdAsync(reserva.Id, Arg.Any<CancellationToken>()).Returns(reserva);
        _codigoGenerator.GenerarCodigo().Returns("EV-000001", "EV-000002");
        _reservaRepository.ExistsCodigoReservaAsync("EV-000001", Arg.Any<CancellationToken>()).Returns(true);
        _reservaRepository.ExistsCodigoReservaAsync("EV-000002", Arg.Any<CancellationToken>()).Returns(false);

        var resultado = await _service.ConfirmarPagoAsync(reserva.Id, CancellationToken.None);

        Assert.False(resultado.IsError);
        Assert.Equal("EV-000002", resultado.Value.CodigoReserva);
    }

    [Fact]
    public async Task CancelarAsync_ConReservaInexistente_DevuelveError()
    {
        _reservaRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Reserva?)null);

        var resultado = await _service.CancelarAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(DomainErrors.Reserva.NoEncontrada, resultado.FirstError);
    }

    [Fact]
    public async Task CancelarAsync_ConReservaYaCancelada_DevuelveError_RF05()
    {
        var evento = CrearEvento(Ahora.AddDays(10));
        var reserva = CrearReserva(evento.Id, EstadoReserva.Cancelada);
        _reservaRepository.GetByIdAsync(reserva.Id, Arg.Any<CancellationToken>()).Returns(reserva);
        _eventoRepository.GetByIdAsync(evento.Id, Arg.Any<CancellationToken>()).Returns(evento);

        var resultado = await _service.CancelarAsync(reserva.Id, CancellationToken.None);

        Assert.Equal(DomainErrors.Reserva.NoSePuedeCancelar, resultado.FirstError);
    }

    [Fact]
    public async Task CancelarAsync_ConfirmadaConMenosDe48Horas_SeMarcaComoPerdida_RN07()
    {
        var evento = CrearEvento(Ahora.AddHours(20));
        var reserva = CrearReserva(evento.Id, EstadoReserva.Confirmada);
        _reservaRepository.GetByIdAsync(reserva.Id, Arg.Any<CancellationToken>()).Returns(reserva);
        _eventoRepository.GetByIdAsync(evento.Id, Arg.Any<CancellationToken>()).Returns(evento);

        var resultado = await _service.CancelarAsync(reserva.Id, CancellationToken.None);

        Assert.False(resultado.IsError);
        Assert.True(reserva.EsPerdida);
        Assert.Equal(Ahora, reserva.FechaCancelacion);
    }

    [Fact]
    public async Task CancelarAsync_ConfirmadaConMasDe48Horas_NoSeMarcaComoPerdida_RN07()
    {
        var evento = CrearEvento(Ahora.AddDays(10));
        var reserva = CrearReserva(evento.Id, EstadoReserva.Confirmada);
        _reservaRepository.GetByIdAsync(reserva.Id, Arg.Any<CancellationToken>()).Returns(reserva);
        _eventoRepository.GetByIdAsync(evento.Id, Arg.Any<CancellationToken>()).Returns(evento);

        var resultado = await _service.CancelarAsync(reserva.Id, CancellationToken.None);

        Assert.False(resultado.IsError);
        Assert.False(reserva.EsPerdida);
    }

    [Fact]
    public async Task CancelarAsync_PendienteDePago_NuncaSeMarcaComoPerdida_RF05()
    {
        var evento = CrearEvento(Ahora.AddHours(5));
        var reserva = CrearReserva(evento.Id, EstadoReserva.PendientePago);
        _reservaRepository.GetByIdAsync(reserva.Id, Arg.Any<CancellationToken>()).Returns(reserva);
        _eventoRepository.GetByIdAsync(evento.Id, Arg.Any<CancellationToken>()).Returns(evento);

        var resultado = await _service.CancelarAsync(reserva.Id, CancellationToken.None);

        Assert.False(resultado.IsError);
        Assert.False(reserva.EsPerdida);
    }
}
