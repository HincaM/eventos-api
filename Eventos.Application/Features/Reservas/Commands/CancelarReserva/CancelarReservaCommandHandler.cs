using ErrorOr;
using Eventos.Application.Interfaces.Services;
using MediatR;

namespace Eventos.Application.Features.Reservas.Commands.CancelarReserva;

public class CancelarReservaCommandHandler(IReservaService reservaService)
    : IRequestHandler<CancelarReservaCommand, ErrorOr<ReservaResponse>>
{
    public Task<ErrorOr<ReservaResponse>> Handle(CancelarReservaCommand request, CancellationToken cancellationToken) =>
        reservaService.CancelarAsync(request.ReservaId, cancellationToken);
}
