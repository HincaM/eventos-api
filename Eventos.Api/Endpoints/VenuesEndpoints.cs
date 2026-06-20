using Eventos.Api.Common.Interfaces;
using Eventos.Application.Features.Venues.Queries.ListarVenues;
using MediatR;

namespace Eventos.Api.Endpoints;

public class VenuesEndpoints : IEndpointsModule
{
    public void Register(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("venues").WithTags("Venues");

        group.MapGet("/listarVenues", ListarVenues);
    }

    private static async Task<IResult> ListarVenues(ISender sender, CancellationToken cancellationToken)
        => (await sender.Send(new ListarVenuesQuery(), cancellationToken)).Match(Results.Ok, Problem);
}
