using ErrorOr;
using Eventos.Domain.Enums;
using MediatR;

namespace Eventos.Application.Features.Eventos.Queries.ListarEventos;

public sealed record ListarEventosQuery(
    TipoEvento? Tipo,
    DateTime? FechaDesde,
    DateTime? FechaHasta,
    int? VenueId,
    EstadoEventoActual? Estado,
    string? Titulo) : IRequest<ErrorOr<List<EventoResponse>>>;
