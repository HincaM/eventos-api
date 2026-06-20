namespace Eventos.Application.Features.Venues;

public record VenueResponse(
    int Id,
    string Nombre,
    int Capacidad,
    string Ciudad);
