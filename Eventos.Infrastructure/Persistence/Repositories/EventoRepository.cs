using Eventos.Application.Interfaces.Repositories;
using Eventos.Application.Interfaces.Services;
using Eventos.Domain.Entities;
using Eventos.Domain.Enums;
using Eventos.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Eventos.Infrastructure.Persistence.Repositories;

public class EventoRepository(EventosDbContext dbContext, IDateTimeProvider dateTimeProvider) : IEventoRepository
{
    public Task<Evento?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Eventos.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public Task<List<Evento>> GetActivosPorVenueAsync(int venueId, CancellationToken cancellationToken) =>
        dbContext.Eventos.AsNoTracking()
            .Where(e => e.VenueId == venueId && e.Estado == EstadoEvento.Activo)
            .ToListAsync(cancellationToken);

    public Task<List<Evento>> ListAsync(EventoFiltro filtro, CancellationToken cancellationToken)
    {
        var query = dbContext.Eventos.AsNoTracking().AsQueryable();

        if (filtro.Tipo is not null)
        {
            query = query.Where(e => e.Tipo == filtro.Tipo);
        }

        if (filtro.FechaDesde is not null)
        {
            query = query.Where(e => e.FechaInicio >= filtro.FechaDesde);
        }

        if (filtro.VenueId is not null)
        {
            query = query.Where(e => e.VenueId == filtro.VenueId);
        }

        if (!string.IsNullOrWhiteSpace(filtro.Titulo))
        {
            query = query.Where(e => e.Titulo.Contains(filtro.Titulo));
        }

        if (filtro.Estado is not null)
        {
            var ahora = dateTimeProvider.Now;
            query = filtro.Estado switch
            {
                EstadoEventoActual.Cancelado => query.Where(e => e.Estado == EstadoEvento.Cancelado),
                EstadoEventoActual.Completado => query.Where(e =>
                    e.Estado == EstadoEvento.Activo && e.FechaFin < ahora),
                _ => query.Where(e => e.Estado == EstadoEvento.Activo && e.FechaFin >= ahora)
            };
        }

        return query.ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Evento evento, CancellationToken cancellationToken)
    {
        await dbContext.Eventos.AddAsync(evento, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
