using ErrorOr;
using Eventos.Application.Features.Reservas;

namespace Eventos.Application.Interfaces.Services;

public interface IReservaService
{
    Task<ErrorOr<ReservaResponse>> ReservarAsync(
        Guid eventoId,
        int cantidad,
        string nombreComprador,
        string emailComprador,
        CancellationToken cancellationToken);

    Task<ErrorOr<ReservaResponse>> ConfirmarPagoAsync(Guid reservaId, CancellationToken cancellationToken);

    Task<ErrorOr<ReservaResponse>> CancelarAsync(Guid reservaId, CancellationToken cancellationToken);
}
