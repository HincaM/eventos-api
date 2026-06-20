using ErrorOr;
using Eventos.Application.Interfaces.Services;
using MediatR;

namespace Eventos.Application.Features.Eventos.Queries.ReporteOcupacionEvento;

public class ReporteOcupacionEventoQueryHandler(IEventoService eventoService)
    : IRequestHandler<ReporteOcupacionEventoQuery, ErrorOr<ReporteOcupacionEventoResponse>>
{
    public Task<ErrorOr<ReporteOcupacionEventoResponse>> Handle(
        ReporteOcupacionEventoQuery request, CancellationToken cancellationToken) =>
        eventoService.ObtenerReporteOcupacionAsync(request.EventoId, cancellationToken);
}
