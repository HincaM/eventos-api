using ErrorOr;
using Eventos.Application.Features.Eventos;
using Eventos.Application.Interfaces.Repositories;
using Eventos.Domain.Enums;

namespace Eventos.Application.Interfaces.Services;

public interface IEventoService
{
    Task<ErrorOr<EventoResponse>> CrearAsync(
        string titulo,
        string descripcion,
        int venueId,
        int capacidadMaxima,
        DateTime fechaInicio,
        DateTime fechaFin,
        decimal precio,
        TipoEvento tipo,
        CancellationToken cancellationToken);

    Task<ErrorOr<List<EventoResponse>>> ListarAsync(EventoFiltro filtro, CancellationToken cancellationToken);

    Task<ErrorOr<ReporteOcupacionEventoResponse>> ObtenerReporteOcupacionAsync(
        Guid eventoId, CancellationToken cancellationToken);
}
