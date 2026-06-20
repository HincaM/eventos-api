using Eventos.Application.Interfaces.Repositories;
using Eventos.Domain.Entities;
using Eventos.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Eventos.Infrastructure.Persistence.Repositories;

public class VenueRepository(EventosDbContext dbContext) : IVenueRepository
{
    public Task<Venue?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Venues.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

    public Task<List<Venue>> GetAllAsync(CancellationToken cancellationToken) =>
        dbContext.Venues.AsNoTracking().ToListAsync(cancellationToken);
}
