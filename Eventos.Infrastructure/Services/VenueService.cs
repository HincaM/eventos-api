using ErrorOr;
using Eventos.Application.Features.Venues;
using Eventos.Application.Interfaces.Repositories;
using Eventos.Application.Interfaces.Services;
using Eventos.Domain.Errors;

namespace Eventos.Infrastructure.Services;

public class VenueService(IVenueRepository venueRepository) : IVenueService
{
    public async Task<ErrorOr<VenueResponse>> ObtenerPorIdAsync(int venueId, CancellationToken cancellationToken)
    {
        var venue = await venueRepository.GetByIdAsync(venueId, cancellationToken);
        if (venue is null)
        {
            return DomainErrors.Venue.NoEncontrado;
        }

        return new VenueResponse(venue.Id, venue.Nombre, venue.Capacidad, venue.Ciudad);
    }

    public async Task<ErrorOr<List<VenueResponse>>> ListarAsync(CancellationToken cancellationToken)
    {
        var venues = await venueRepository.GetAllAsync(cancellationToken);
        return venues.Select(v => new VenueResponse(v.Id, v.Nombre, v.Capacidad, v.Ciudad)).ToList();
    }
}
