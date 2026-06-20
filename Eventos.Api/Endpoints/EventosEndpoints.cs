using Eventos.Api.Common.Interfaces;
using Eventos.Application.Features.Eventos.Commands.CrearEvento;
using Eventos.Application.Features.Eventos.Queries.ListarEventos;
using Eventos.Application.Features.Eventos.Queries.ReporteOcupacionEvento;
using MediatR;

namespace Eventos.Api.Endpoints;

public class EventosEndpoints : IEndpointsModule
{
    public void Register(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("eventos").WithTags("Eventos");

        group.MapPost("/", CrearEvento).RequireAuthorization();
        group.MapGet("/", ListarEventos);
        group.MapGet("/{id:guid}/reporte-ocupacion", ObtenerReporteOcupacion).RequireAuthorization();
    }

    private static async Task<IResult> CrearEvento(CrearEventoCommand request, ISender sender, CancellationToken cancellationToken)
        => (await sender.Send(request, cancellationToken)).Match(Results.Ok, Problem);

    private static async Task<IResult> ListarEventos([AsParameters] ListarEventosQuery query, ISender sender, CancellationToken cancellationToken)
        => (await sender.Send(query, cancellationToken)).Match(Results.Ok, Problem);

    private static async Task<IResult> ObtenerReporteOcupacion(Guid id, ISender sender, CancellationToken cancellationToken)
        => (await sender.Send(new ReporteOcupacionEventoQuery(id), cancellationToken)).Match(Results.Ok, Problem);
}
