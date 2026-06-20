using ErrorOr;
using Eventos.Application.Features.Eventos;
using Eventos.Domain.Enums;
using MediatR;

namespace Eventos.Application.Features.Eventos.Commands.CrearEvento;

public sealed record CrearEventoCommand(
    string Titulo,
    string Descripcion,
    int VenueId,
    int CapacidadMaxima,
    DateTime FechaInicio,
    DateTime FechaFin,
    decimal Precio,
    TipoEvento Tipo) : IRequest<ErrorOr<EventoResponse>>;
