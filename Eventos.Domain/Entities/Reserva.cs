using Eventos.Domain.Common;
using Eventos.Domain.Enums;

namespace Eventos.Domain.Entities;

public class Reserva : Entity
{
    public Guid EventoId { get; private init; }
    public int Cantidad { get; private init; }
    public string NombreComprador { get; private init; } = string.Empty;
    public string EmailComprador { get; private init; } = string.Empty;
    public EstadoReserva Estado { get; private set; }
    public string? CodigoReserva { get; private set; }
    public DateTime FechaReserva { get; private init; }
    public DateTime? FechaCancelacion { get; private set; }
    public bool EsPerdida { get; private set; }

    public Reserva(
        Guid id,
        Guid eventoId,
        int cantidad,
        string nombreComprador,
        string emailComprador,
        EstadoReserva estado,
        DateTime fechaReserva) : base(id)
    {
        EventoId = eventoId;
        Cantidad = cantidad;
        NombreComprador = nombreComprador;
        EmailComprador = emailComprador;
        Estado = estado;
        FechaReserva = fechaReserva;
    }

    public void ConfirmarPago(string codigoReserva)
    {
        Estado = EstadoReserva.Confirmada;
        CodigoReserva = codigoReserva;
    }

    public void Cancelar(DateTime ahora, bool esPerdida)
    {
        Estado = EstadoReserva.Cancelada;
        FechaCancelacion = ahora;
        EsPerdida = esPerdida;
    }
}
