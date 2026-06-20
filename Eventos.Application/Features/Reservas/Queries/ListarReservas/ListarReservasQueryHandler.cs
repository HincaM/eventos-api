using ErrorOr;
using Eventos.Application.Interfaces.Repositories;
using Eventos.Application.Interfaces.Services;
using MediatR;

namespace Eventos.Application.Features.Reservas.Queries.ListarReservas;

public class ListarReservasQueryHandler(IReservaService reservaService)
    : IRequestHandler<ListarReservasQuery, ErrorOr<List<ReservaResponse>>>
{
    public Task<ErrorOr<List<ReservaResponse>>> Handle(ListarReservasQuery request, CancellationToken cancellationToken)
    {
        var filtro = new ReservaFiltro(request.EventoId, request.Estado, request.NombreComprador);
        return reservaService.ListarAsync(filtro, cancellationToken);
    }
}
