using Eventos.Application.Interfaces.Repositories;
using Eventos.Application.Interfaces.Services;
using Eventos.Domain.Entities;
using Eventos.Domain.Enums;
using Eventos.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Eventos.Infrastructure.Persistence.Repositories;

public class EventoRepository(EventosDbContext dbContext, IDateTimeProvider dateTimeProvider) : Repository<Evento>(dbContext), IEventoRepository
{
    public async Task<Evento?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        await GetQuery().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<List<Evento>> GetActivosPorVenueAsync(int venueId, CancellationToken cancellationToken) =>
        await GetQuery()
            .Where(e => e.VenueId == venueId && e.Estado == EstadoEvento.Activo)
            .ToListAsync(cancellationToken);

    public async Task<List<Evento>> ListAsync(EventoFiltro filtro, CancellationToken cancellationToken)
    {
        IQueryable<Evento> query = GetQuery();

        if (filtro.Tipo is not null)
        {
            query = query.Where(e => e.Tipo == filtro.Tipo);
        }

        if (filtro.FechaDesde is not null)
        {
            query = query.Where(e => e.FechaInicio >= filtro.FechaDesde);
        }

        if (filtro.FechaHasta is not null)
        {
            var finDelDia = filtro.FechaHasta.Value.Date.AddDays(1);
            query = query.Where(e => e.FechaInicio < finDelDia);
        }

        if (filtro.VenueId is not null)
        {
            query = query.Where(e => e.VenueId == filtro.VenueId);
        }

        if (!string.IsNullOrWhiteSpace(filtro.Titulo))
        {
            query = query.Where(e => e.Titulo.ToUpper().Contains(filtro.Titulo.ToUpper()));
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

        return await query.ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Evento evento, CancellationToken cancellationToken)
    {
        await Add(evento, cancellationToken);
        await SaveChanges(cancellationToken);
    }

    public async Task<int> MarcarVencidosComoCompletadosAsync(DateTime ahora, CancellationToken cancellationToken)
    {
        var vencidos = await dbContext.Eventos
            .Where(e => e.Estado == EstadoEvento.Activo && e.FechaFin < ahora)
            .ToListAsync(cancellationToken);

        foreach (var evento in vencidos)
        {
            evento.Completar();
        }

        if (vencidos.Count > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return vencidos.Count;
    }
}
