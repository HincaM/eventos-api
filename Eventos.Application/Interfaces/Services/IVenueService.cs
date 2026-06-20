using ErrorOr;
using Eventos.Application.Features.Venues;

namespace Eventos.Application.Interfaces.Services;

public interface IVenueService
{
    Task<ErrorOr<VenueResponse>> ObtenerPorIdAsync(int venueId, CancellationToken cancellationToken);
    Task<ErrorOr<List<VenueResponse>>> ListarAsync(CancellationToken cancellationToken);
}
