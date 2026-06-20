using ErrorOr;
using Eventos.Application.Interfaces.Services;
using MediatR;

namespace Eventos.Application.Features.Reservas.Commands.ReservarEntrada;

public class ReservarEntradaCommandHandler(IReservaService reservaService)
    : IRequestHandler<ReservarEntradaCommand, ErrorOr<ReservaResponse>>
{
    public Task<ErrorOr<ReservaResponse>> Handle(ReservarEntradaCommand request, CancellationToken cancellationToken) =>
        reservaService.ReservarAsync(
            request.EventoId, request.Cantidad, request.NombreComprador, request.EmailComprador, cancellationToken);
}
