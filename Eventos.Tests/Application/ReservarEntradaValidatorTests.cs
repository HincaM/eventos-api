using Eventos.Application.Features.Reservas.Commands.ReservarEntrada;
using Eventos.Application.Interfaces.Repositories;
using Eventos.Domain.Entities;
using Eventos.Domain.Enums;
using Eventos.Tests.Common;
using NSubstitute;
using Xunit;

namespace Eventos.Tests.Application;

public class ReservarEntradaValidatorTests
{
    private static readonly DateTime Ahora = new(2026, 6, 20, 10, 0, 0);
    private readonly IEventoRepository _eventoRepository = Substitute.For<IEventoRepository>();
    private readonly IReservaRepository _reservaRepository = Substitute.For<IReservaRepository>();
    private readonly ReservarEntradaValidator _validator;

    public ReservarEntradaValidatorTests()
    {
        _reservaRepository.GetCantidadOcupadaAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(0);
        _validator = new ReservarEntradaValidator(_eventoRepository, _reservaRepository, new FakeDateTimeProvider(Ahora));
    }

    private static Evento CrearEvento(DateTime fechaInicio, decimal precio = 50, int capacidad = 100) =>
        new(Guid.NewGuid(), "Conferencia", "Descripcion de prueba suficientemente larga.", 1, capacidad,
            fechaInicio, fechaInicio.AddHours(2), precio, TipoEvento.Conferencia, EstadoEvento.Activo);

    private void ConfigurarEvento(Evento evento) =>
        _eventoRepository.GetByIdAsync(evento.Id, Arg.Any<CancellationToken>()).Returns(evento);

    private static ReservarEntradaCommand Comando(Guid eventoId, int cantidad = 2) =>
        new(eventoId, cantidad, "Juan Perez", "juan@test.com");

    [Fact]
    public async Task Validar_ConComandoValido_NoDevuelveErrores()
    {
        var evento = CrearEvento(Ahora.AddDays(5));
        ConfigurarEvento(evento);

        var resultado = await _validator.ValidateAsync(Comando(evento.Id));

        Assert.True(resultado.IsValid);
    }

    [Fact]
    public async Task Validar_ConCantidadMenorAUno_DevuelveError()
    {
        var resultado = await _validator.ValidateAsync(Comando(Guid.NewGuid(), 0));

        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(ReservarEntradaCommand.Cantidad));
    }

    [Fact]
    public async Task Validar_ConEmailInvalido_DevuelveError()
    {
        var comando = Comando(Guid.NewGuid()) with { EmailComprador = "no-es-un-email" };

        var resultado = await _validator.ValidateAsync(comando);

        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(ReservarEntradaCommand.EmailComprador));
    }

    [Fact]
    public async Task Validar_ConMenosDeUnaHoraParaElEvento_DevuelveError_RN04()
    {
        var evento = CrearEvento(Ahora.AddMinutes(30));
        ConfigurarEvento(evento);

        var resultado = await _validator.ValidateAsync(Comando(evento.Id));

        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(ReservarEntradaCommand.EventoId));
    }

    [Fact]
    public async Task Validar_ConMenosDe24HorasYMasDeCincoEntradas_DevuelveError_RN05()
    {
        var evento = CrearEvento(Ahora.AddHours(10));
        ConfigurarEvento(evento);

        var resultado = await _validator.ValidateAsync(Comando(evento.Id, 6));

        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(ReservarEntradaCommand.Cantidad));
    }

    [Fact]
    public async Task Validar_ConPrecioMayorA100YMasDeDiezEntradas_DevuelveError_RN05()
    {
        var evento = CrearEvento(Ahora.AddDays(10), precio: 150);
        ConfigurarEvento(evento);

        var resultado = await _validator.ValidateAsync(Comando(evento.Id, 11));

        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(ReservarEntradaCommand.Cantidad));
    }

    [Fact]
    public async Task Validar_ConCantidadSuperiorADisponibles_DevuelveError()
    {
        var evento = CrearEvento(Ahora.AddDays(10), capacidad: 5);
        ConfigurarEvento(evento);
        _reservaRepository.GetCantidadOcupadaAsync(evento.Id, Arg.Any<CancellationToken>()).Returns(4);

        var resultado = await _validator.ValidateAsync(Comando(evento.Id, 2));

        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(ReservarEntradaCommand.Cantidad));
    }
}
