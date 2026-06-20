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

        group.MapPost("/crearEvento", Crear).RequireAuthorization();
        group.MapGet("/listarEventos", Listar);
        group.MapGet("/reporte-ocupacion/{id:guid}", ObtenerReporteOcupacion).RequireAuthorization();
    }

    private static async Task<IResult> Crear(CrearEventoCommand request, ISender sender, CancellationToken cancellationToken)
        => (await sender.Send(request, cancellationToken)).Match(Results.Ok, Problem);

    private static async Task<IResult> Listar([AsParameters] ListarEventosQuery query, ISender sender, CancellationToken cancellationToken)
        => (await sender.Send(query, cancellationToken)).Match(Results.Ok, Problem);

    private static async Task<IResult> ObtenerReporteOcupacion(Guid id, ISender sender, CancellationToken cancellationToken)
        => (await sender.Send(new ReporteOcupacionEventoQuery(id), cancellationToken)).Match(Results.Ok, Problem);
}
