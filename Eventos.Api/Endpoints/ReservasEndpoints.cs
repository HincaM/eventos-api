using Eventos.Api.Common.Interfaces;
using Eventos.Application.Features.Reservas.Commands.CancelarReserva;
using Eventos.Application.Features.Reservas.Commands.ConfirmarPagoReserva;
using Eventos.Application.Features.Reservas.Commands.ReservarEntrada;
using Eventos.Application.Features.Reservas.Queries.ListarReservas;
using MediatR;

namespace Eventos.Api.Endpoints;

public class ReservasEndpoints : IEndpointsModule
{
    public void Register(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("reservas").WithTags("Reservas");

        group.MapPost("reservar-entrada", ReservarEntrada);
        group.MapGet("listarReservas", Listar).RequireAuthorization();
        group.MapPatch("confirmar-pago/{id:guid}", ConfirmarPago).RequireAuthorization();
        group.MapPatch("cancelar/{id:guid}", CancelarReserva);
    }

    private static async Task<IResult> ReservarEntrada(ReservarEntradaCommand command, ISender sender, CancellationToken cancellationToken)
        => (await sender.Send(command, cancellationToken)).Match(Results.Ok, Problem);

    private static async Task<IResult> Listar([AsParameters] ListarReservasQuery query, ISender sender, CancellationToken cancellationToken)
        => (await sender.Send(query, cancellationToken)).Match(Results.Ok, Problem);

    private static async Task<IResult> ConfirmarPago(Guid id, ISender sender, CancellationToken cancellationToken)
        => (await sender.Send(new ConfirmarPagoReservaCommand(id), cancellationToken)).Match(Results.Ok, Problem);

    private static async Task<IResult> CancelarReserva(Guid id, ISender sender, CancellationToken cancellationToken)
        => (await sender.Send(new CancelarReservaCommand(id), cancellationToken)).Match(Results.Ok, Problem);
}
