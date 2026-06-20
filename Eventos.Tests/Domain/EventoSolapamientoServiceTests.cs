using Eventos.Domain.Entities;
using Eventos.Domain.Enums;
using Eventos.Domain.Services;
using Xunit;

namespace Eventos.Tests.Domain;

public class EventoSolapamientoServiceTests
{
    private readonly EventoSolapamientoService _service = new();

    private static Evento CrearEvento(
        DateTime fechaInicio, DateTime fechaFin, EstadoEvento estado = EstadoEvento.Activo, Guid? id = null) =>
        new(id ?? Guid.NewGuid(), "Titulo evento", "Descripcion del evento de prueba", 1, 100,
            fechaInicio, fechaFin, 50, TipoEvento.Conferencia, estado);

    [Fact]
    public void HaySolapamiento_ConHorariosSuperpuestos_DevuelveTrue()
    {
        var existente = CrearEvento(new DateTime(2026, 1, 1, 10, 0, 0), new DateTime(2026, 1, 1, 12, 0, 0));
        var candidato = CrearEvento(new DateTime(2026, 1, 1, 11, 0, 0), new DateTime(2026, 1, 1, 13, 0, 0));

        var resultado = _service.HaySolapamiento(candidato, [existente]);

        Assert.True(resultado);
    }

    [Fact]
    public void HaySolapamiento_ConHorariosNoSuperpuestos_DevuelveFalse()
    {
        var existente = CrearEvento(new DateTime(2026, 1, 1, 10, 0, 0), new DateTime(2026, 1, 1, 12, 0, 0));
        var candidato = CrearEvento(new DateTime(2026, 1, 1, 12, 0, 0), new DateTime(2026, 1, 1, 14, 0, 0));

        var resultado = _service.HaySolapamiento(candidato, [existente]);

        Assert.False(resultado);
    }

    [Fact]
    public void HaySolapamiento_IgnoraEventosCancelados()
    {
        var existente = CrearEvento(
            new DateTime(2026, 1, 1, 10, 0, 0), new DateTime(2026, 1, 1, 12, 0, 0), EstadoEvento.Cancelado);
        var candidato = CrearEvento(new DateTime(2026, 1, 1, 11, 0, 0), new DateTime(2026, 1, 1, 13, 0, 0));

        var resultado = _service.HaySolapamiento(candidato, [existente]);

        Assert.False(resultado);
    }

    [Fact]
    public void HaySolapamiento_IgnoraElMismoEvento()
    {
        var id = Guid.NewGuid();
        var existente = CrearEvento(new DateTime(2026, 1, 1, 10, 0, 0), new DateTime(2026, 1, 1, 12, 0, 0), id: id);
        var candidato = CrearEvento(new DateTime(2026, 1, 1, 10, 0, 0), new DateTime(2026, 1, 1, 12, 0, 0), id: id);

        var resultado = _service.HaySolapamiento(candidato, [existente]);

        Assert.False(resultado);
    }
}
