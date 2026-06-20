using Eventos.Domain.Enums;

namespace Eventos.Application.Interfaces.Repositories;

public sealed record EventoFiltro(
    TipoEvento? Tipo,
    DateTime? FechaDesde,
    DateTime? FechaHasta,
    int? VenueId,
    EstadoEventoActual? Estado,
    string? Titulo);
