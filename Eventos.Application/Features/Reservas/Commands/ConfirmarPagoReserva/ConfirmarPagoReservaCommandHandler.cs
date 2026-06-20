using ErrorOr;
using Eventos.Application.Interfaces.Services;
using MediatR;

namespace Eventos.Application.Features.Reservas.Commands.ConfirmarPagoReserva;

public class ConfirmarPagoReservaCommandHandler(IReservaService reservaService)
    : IRequestHandler<ConfirmarPagoReservaCommand, ErrorOr<ReservaResponse>>
{
    public Task<ErrorOr<ReservaResponse>> Handle(ConfirmarPagoReservaCommand request, CancellationToken cancellationToken) =>
        reservaService.ConfirmarPagoAsync(request.ReservaId, cancellationToken);
}
