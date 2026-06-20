using ErrorOr;
using Eventos.Application.Interfaces.Repositories;
using Eventos.Application.Interfaces.Services;
using MediatR;

namespace Eventos.Application.Features.Eventos.Queries.ListarEventos;

public class ListarEventosQueryHandler(IEventoService eventoService)
    : IRequestHandler<ListarEventosQuery, ErrorOr<List<EventoResponse>>>
{
    public Task<ErrorOr<List<EventoResponse>>> Handle(ListarEventosQuery request, CancellationToken cancellationToken)
    {
        var filtro = new EventoFiltro(
            request.Tipo, request.FechaDesde, request.FechaHasta, request.VenueId, request.Estado, request.Titulo);
        return eventoService.ListarAsync(filtro, cancellationToken);
    }
}
