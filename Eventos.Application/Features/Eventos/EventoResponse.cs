namespace Eventos.Application.Features.Eventos;

public sealed record EventoResponse(
    Guid Id,
    string Titulo,
    string Descripcion,
    int VenueId,
    int CapacidadMaxima,
    DateTime FechaInicio,
    DateTime FechaFin,
    decimal Precio,
    string Tipo,
    string Estado);
