using ErrorOr;
using MediatR;

namespace Eventos.Application.Features.Reservas.Commands.ConfirmarPagoReserva;

public sealed record ConfirmarPagoReservaCommand(Guid ReservaId) : IRequest<ErrorOr<ReservaResponse>>;
