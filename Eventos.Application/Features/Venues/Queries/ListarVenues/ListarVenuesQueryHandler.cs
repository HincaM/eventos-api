using ErrorOr;
using Eventos.Application.Interfaces.Services;
using MediatR;

namespace Eventos.Application.Features.Venues.Queries.ListarVenues;

public class ListarVenuesQueryHandler(IVenueService venueService)
    : IRequestHandler<ListarVenuesQuery, ErrorOr<List<VenueResponse>>>
{
    public Task<ErrorOr<List<VenueResponse>>> Handle(ListarVenuesQuery request, CancellationToken cancellationToken) =>
        venueService.ListarAsync(cancellationToken);
}
