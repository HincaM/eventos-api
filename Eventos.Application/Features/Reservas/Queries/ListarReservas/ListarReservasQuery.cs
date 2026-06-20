using ErrorOr;
using Eventos.Domain.Enums;
using MediatR;

namespace Eventos.Application.Features.Reservas.Queries.ListarReservas;

public sealed record ListarReservasQuery(
    Guid? EventoId,
    EstadoReserva? Estado,
    string? NombreComprador) : IRequest<ErrorOr<List<ReservaResponse>>>;
