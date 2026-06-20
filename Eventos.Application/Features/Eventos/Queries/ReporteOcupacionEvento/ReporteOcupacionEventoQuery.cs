using ErrorOr;
using MediatR;

namespace Eventos.Application.Features.Eventos.Queries.ReporteOcupacionEvento;

public sealed record ReporteOcupacionEventoQuery(Guid EventoId) : IRequest<ErrorOr<ReporteOcupacionEventoResponse>>;
