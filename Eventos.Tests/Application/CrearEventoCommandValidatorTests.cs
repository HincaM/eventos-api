using Eventos.Application.Features.Eventos.Commands.CrearEvento;
using Eventos.Application.Interfaces.Repositories;
using Eventos.Domain.Entities;
using Eventos.Domain.Enums;
using Eventos.Tests.Common;
using NSubstitute;
using Xunit;

namespace Eventos.Tests.Application;

public class CrearEventoCommandValidatorTests
{
    private static readonly DateTime Ahora = new(2026, 6, 20, 10, 0, 0);
    private readonly IVenueRepository _venueRepository = Substitute.For<IVenueRepository>();
    private readonly CrearEventoCommandValidator _validator;

    public CrearEventoCommandValidatorTests()
    {
        _venueRepository.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(new Venue(1, "Auditorio Central", 200, "Bogota"));
        _validator = new CrearEventoCommandValidator(_venueRepository, new FakeDateTimeProvider(Ahora));
    }

    private static CrearEventoCommand ComandoValido() => new(
        "Conferencia de tecnologia",
        "Descripcion suficientemente larga para pasar la validacion.",
        1,
        100,
        Ahora.AddDays(5),
        Ahora.AddDays(5).AddHours(2),
        50,
        TipoEvento.Conferencia);

    [Fact]
    public async Task Validar_ConComandoValido_NoDevuelveErrores()
    {
        var resultado = await _validator.ValidateAsync(ComandoValido());

        Assert.True(resultado.IsValid);
    }

    [Theory]
    [InlineData("Hola")]
    [InlineData("Este titulo tiene mas de cien caracteres y por lo tanto debe fallar la validacion de longitud establecida")]
    public async Task Validar_ConTituloFueraDeRango_DevuelveError(string titulo)
    {
        var comando = ComandoValido() with { Titulo = titulo };

        var resultado = await _validator.ValidateAsync(comando);

        Assert.False(resultado.IsValid);
        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(CrearEventoCommand.Titulo));
    }

    [Theory]
    [InlineData("Corta")]
    public async Task Validar_ConDescripcionFueraDeRango_DevuelveError(string descripcion)
    {
        var comando = ComandoValido() with { Descripcion = descripcion };

        var resultado = await _validator.ValidateAsync(comando);

        Assert.False(resultado.IsValid);
        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(CrearEventoCommand.Descripcion));
    }

    [Fact]
    public async Task Validar_ConVenueInvalido_DevuelveError()
    {
        var comando = ComandoValido() with { VenueId = 0 };

        var resultado = await _validator.ValidateAsync(comando);

        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(CrearEventoCommand.VenueId));
    }

    [Fact]
    public async Task Validar_ConCapacidadMaximaNoPositiva_DevuelveError()
    {
        var comando = ComandoValido() with { CapacidadMaxima = 0 };

        var resultado = await _validator.ValidateAsync(comando);

        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(CrearEventoCommand.CapacidadMaxima));
    }

    [Fact]
    public async Task Validar_ConCapacidadSuperiorALaDelVenue_DevuelveError_RN01()
    {
        var comando = ComandoValido() with { CapacidadMaxima = 201 };

        var resultado = await _validator.ValidateAsync(comando);

        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(CrearEventoCommand.CapacidadMaxima));
    }

    [Fact]
    public async Task Validar_ConFechaInicioEnElPasado_DevuelveError()
    {
        var comando = ComandoValido() with { FechaInicio = Ahora.AddDays(-1) };

        var resultado = await _validator.ValidateAsync(comando);

        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(CrearEventoCommand.FechaInicio));
    }

    [Fact]
    public async Task Validar_ConInicioSabadoDespuesDeLas22_DevuelveError_RN03()
    {
        var sabado = new DateTime(2026, 6, 27, 22, 30, 0);
        Assert.Equal(DayOfWeek.Saturday, sabado.DayOfWeek);
        var comando = ComandoValido() with { FechaInicio = sabado, FechaFin = sabado.AddHours(2) };

        var resultado = await _validator.ValidateAsync(comando);

        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(CrearEventoCommand.FechaInicio));
    }

    [Fact]
    public async Task Validar_ConInicioSabadoAntesDeLas22_NoDevuelveErrorPorHorarioNocturno()
    {
        var sabado = new DateTime(2026, 6, 27, 20, 0, 0);
        var comando = ComandoValido() with { FechaInicio = sabado, FechaFin = sabado.AddHours(2) };

        var resultado = await _validator.ValidateAsync(comando);

        Assert.True(resultado.IsValid);
    }

    [Fact]
    public async Task Validar_ConFechaFinAnteriorOIgualAInicio_DevuelveError()
    {
        var comando = ComandoValido() with { FechaFin = ComandoValido().FechaInicio };

        var resultado = await _validator.ValidateAsync(comando);

        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(CrearEventoCommand.FechaFin));
    }

    [Fact]
    public async Task Validar_ConPrecioNoPositivo_DevuelveError()
    {
        var comando = ComandoValido() with { Precio = 0 };

        var resultado = await _validator.ValidateAsync(comando);

        Assert.Contains(resultado.Errors, e => e.PropertyName == nameof(CrearEventoCommand.Precio));
    }
}
