using ErrorOr;
using MediatR;

namespace Eventos.Application.Features.Venues.Queries.ListarVenues;

public sealed record ListarVenuesQuery : IRequest<ErrorOr<List<VenueResponse>>>;
