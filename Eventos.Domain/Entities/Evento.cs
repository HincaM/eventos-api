using Eventos.Domain.Common;
using Eventos.Domain.Enums;

namespace Eventos.Domain.Entities;

public class Evento : Entity
{
    public string Titulo { get; private set; } = string.Empty;
    public string Descripcion { get; private set; } = string.Empty;
    public int VenueId { get; private init; }
    public int CapacidadMaxima { get; private init; }
    public DateTime FechaInicio { get; private init; }
    public DateTime FechaFin { get; private init; }
    public decimal Precio { get; private init; }
    public TipoEvento Tipo { get; private init; }
    public EstadoEvento Estado { get; private set; }

    public Evento(
        Guid id,
        string titulo,
        string descripcion,
        int venueId,
        int capacidadMaxima,
        DateTime fechaInicio,
        DateTime fechaFin,
        decimal precio,
        TipoEvento tipo,
        EstadoEvento estado) : base(id)
    {
        Titulo = titulo;
        Descripcion = descripcion;
        VenueId = venueId;
        CapacidadMaxima = capacidadMaxima;
        FechaInicio = fechaInicio;
        FechaFin = fechaFin;
        Precio = precio;
        Tipo = tipo;
        Estado = estado;
    }

    public void Cancelar() => Estado = EstadoEvento.Cancelado;

    public void Completar() => Estado = EstadoEvento.Completado;

    public EstadoEventoActual EstadoActual(DateTime ahora)
    {
        if (Estado == EstadoEvento.Cancelado)
        {
            return EstadoEventoActual.Cancelado;
        }

        return Estado == EstadoEvento.Completado || ahora > FechaFin
            ? EstadoEventoActual.Completado
            : EstadoEventoActual.Activo;
    }
}
