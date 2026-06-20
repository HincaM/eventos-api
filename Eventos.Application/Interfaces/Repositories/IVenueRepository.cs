using Eventos.Domain.Entities;

namespace Eventos.Application.Interfaces.Repositories;

public interface IVenueRepository
{
    Task<Venue?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<List<Venue>> GetAllAsync(CancellationToken cancellationToken);
}
