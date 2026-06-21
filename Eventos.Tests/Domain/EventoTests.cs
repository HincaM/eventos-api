using Eventos.Domain.Entities;
using Eventos.Domain.Enums;
using Xunit;

namespace Eventos.Tests.Domain;

public class EventoTests
{
    private static Evento CrearEvento(DateTime fechaInicio, DateTime fechaFin, EstadoEvento estado = EstadoEvento.Activo) =>
        new(Guid.NewGuid(), "Titulo evento", "Descripcion del evento de prueba", 1, 100,
            fechaInicio, fechaFin, 50, TipoEvento.Conferencia, estado);

    [Fact]
    public void EstadoActual_CuandoEstaCancelado_DevuelveCancelado()
    {
        var evento = CrearEvento(
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 2), EstadoEvento.Cancelado);

        var estado = evento.EstadoActual(new DateTime(2026, 1, 1));

        Assert.Equal(EstadoEventoActual.Cancelado, estado);
    }

    [Fact]
    public void EstadoActual_CuandoAhoraSuperaFechaFin_DevuelveCompletado()
    {
        var evento = CrearEvento(new DateTime(2026, 1, 1), new DateTime(2026, 1, 2));

        var estado = evento.EstadoActual(new DateTime(2026, 1, 3));

        Assert.Equal(EstadoEventoActual.Completado, estado);
    }

    [Fact]
    public void EstadoActual_CuandoAhoraNoSuperaFechaFin_DevuelveActivo()
    {
        var evento = CrearEvento(new DateTime(2026, 1, 1), new DateTime(2026, 1, 2));

        var estado = evento.EstadoActual(new DateTime(2026, 1, 1, 12, 0, 0));

        Assert.Equal(EstadoEventoActual.Activo, estado);
    }

    [Fact]
    public void Cancelar_CambiaEstadoACancelado()
    {
        var evento = CrearEvento(new DateTime(2026, 1, 1), new DateTime(2026, 1, 2));

        evento.Cancelar();

        Assert.Equal(EstadoEventoActual.Cancelado, evento.EstadoActual(new DateTime(2026, 1, 1)));
    }

    [Fact]
    public void Completar_CambiaEstadoACompletado()
    {
        var evento = CrearEvento(new DateTime(2026, 1, 1), new DateTime(2026, 1, 2));

        evento.Completar();

        Assert.Equal(EstadoEventoActual.Completado, evento.EstadoActual(new DateTime(2026, 1, 1)));
    }
}
