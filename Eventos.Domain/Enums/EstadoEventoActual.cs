namespace Eventos.Domain.Enums;

/// <summary>
/// Estado calculado del evento (ver RN-06): no se persiste, se deriva de EstadoEvento + FechaFin.
/// </summary>
public enum EstadoEventoActual
{
    Activo,
    Cancelado,
    Completado
}
