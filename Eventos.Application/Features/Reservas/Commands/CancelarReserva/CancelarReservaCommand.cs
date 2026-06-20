using ErrorOr;
using MediatR;

namespace Eventos.Application.Features.Reservas.Commands.CancelarReserva;

public sealed record CancelarReservaCommand(Guid ReservaId) : IRequest<ErrorOr<ReservaResponse>>;
