using Eventos.Domain.Entities;
using Eventos.Domain.Enums;
using Xunit;

namespace Eventos.Tests.Domain;

public class ReservaTests
{
    private static Reserva CrearReserva(EstadoReserva estado = EstadoReserva.PendientePago) =>
        new(Guid.NewGuid(), Guid.NewGuid(), 2, "Juan Perez", "juan@test.com", estado, new DateTime(2026, 1, 1));

    [Fact]
    public void ConfirmarPago_CambiaEstadoYAsignaCodigo()
    {
        var reserva = CrearReserva();

        reserva.ConfirmarPago("EV-123456");

        Assert.Equal(EstadoReserva.Confirmada, reserva.Estado);
        Assert.Equal("EV-123456", reserva.CodigoReserva);
    }

    [Fact]
    public void Cancelar_RegistraFechaCancelacionYEstado()
    {
        var reserva = CrearReserva(EstadoReserva.Confirmada);
        var ahora = new DateTime(2026, 1, 5);

        reserva.Cancelar(ahora, esPerdida: false);

        Assert.Equal(EstadoReserva.Cancelada, reserva.Estado);
        Assert.Equal(ahora, reserva.FechaCancelacion);
        Assert.False(reserva.EsPerdida);
    }

    [Fact]
    public void Cancelar_ConPenalizacion_MarcaComoPerdida()
    {
        var reserva = CrearReserva(EstadoReserva.Confirmada);

        reserva.Cancelar(new DateTime(2026, 1, 5), esPerdida: true);

        Assert.True(reserva.EsPerdida);
    }
}
