using ErrorOr;
using MediatR;

namespace Eventos.Application.Features.Reservas.Commands.ReservarEntrada;

public sealed record ReservarEntradaCommand(
    Guid EventoId,
    int Cantidad,
    string NombreComprador,
    string EmailComprador) : IRequest<ErrorOr<ReservaResponse>>;
