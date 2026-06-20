using ErrorOr;
using Eventos.Application.Features.Reservas;
using Eventos.Application.Interfaces.Repositories;

namespace Eventos.Application.Interfaces.Services;

public interface IReservaService
{
    Task<ErrorOr<ReservaResponse>> ReservarAsync(
        Guid eventoId,
        int cantidad,
        string nombreComprador,
        string emailComprador,
        CancellationToken cancellationToken);

    Task<ErrorOr<List<ReservaResponse>>> ListarAsync(ReservaFiltro filtro, CancellationToken cancellationToken);

    Task<ErrorOr<ReservaResponse>> ConfirmarPagoAsync(Guid reservaId, CancellationToken cancellationToken);

    Task<ErrorOr<ReservaResponse>> CancelarAsync(Guid reservaId, CancellationToken cancellationToken);
}
