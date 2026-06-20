using ErrorOr;
using Eventos.Application.Interfaces.Services;
using MediatR;

namespace Eventos.Application.Features.Eventos.Commands.CrearEvento;

public class CrearEventoCommandHandler(IEventoService eventoService)
    : IRequestHandler<CrearEventoCommand, ErrorOr<EventoResponse>>
{
    public Task<ErrorOr<EventoResponse>> Handle(CrearEventoCommand request, CancellationToken cancellationToken) =>
        eventoService.CrearAsync(
            request.Titulo,
            request.Descripcion,
            request.VenueId,
            request.CapacidadMaxima,
            request.FechaInicio,
            request.FechaFin,
            request.Precio,
            request.Tipo,
            cancellationToken);
}
