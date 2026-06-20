using Eventos.Application.Interfaces.Repositories;
using Eventos.Domain.Entities;
using Eventos.Domain.Enums;
using Eventos.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Eventos.Infrastructure.Persistence.Repositories;

public class ReservaRepository(EventosDbContext dbContext) : Repository<Reserva>(dbContext), IReservaRepository
{
    public Task<Reserva?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        GetQuery().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public Task<List<Reserva>> ListAsync(ReservaFiltro filtro, CancellationToken cancellationToken)
    {
        var query = GetQuery();

        if (filtro.EventoId is not null)
        {
            query = query.Where(r => r.EventoId == filtro.EventoId);
        }

        if (filtro.Estado is not null)
        {
            query = query.Where(r => r.Estado == filtro.Estado);
        }

        if (!string.IsNullOrWhiteSpace(filtro.NombreComprador))
        {
            query = query.Where(r => r.NombreComprador.ToUpper().Contains(filtro.NombreComprador.ToUpper()));
        }

        return query.OrderByDescending(r => r.FechaReserva).ToListAsync(cancellationToken);
    }

    public Task<int> GetCantidadOcupadaAsync(Guid eventoId, CancellationToken cancellationToken) =>
        GetQuery()
            .Where(r => r.EventoId == eventoId &&
                (r.Estado == EstadoReserva.PendientePago ||
                 r.Estado == EstadoReserva.Confirmada ||
                 (r.Estado == EstadoReserva.Cancelada && r.EsPerdida)))
            .SumAsync(r => r.Cantidad, cancellationToken);

    public Task<int> GetCantidadConfirmadaAsync(Guid eventoId, CancellationToken cancellationToken) =>
        GetQuery()
            .Where(r => r.EventoId == eventoId && r.Estado == EstadoReserva.Confirmada)
            .SumAsync(r => r.Cantidad, cancellationToken);

    public Task<bool> ExistsCodigoReservaAsync(string codigo, CancellationToken cancellationToken) =>
        GetQuery()
            .AnyAsync(r => r.CodigoReserva == codigo, cancellationToken);

    public async Task AddAsync(Reserva reserva, CancellationToken cancellationToken)
    {
        await Add(reserva, cancellationToken);
        await SaveChanges(cancellationToken);
    }

    public async Task UpdateAsync(Reserva reserva, CancellationToken cancellationToken)
    {
        Update(reserva);
        await SaveChanges(cancellationToken);
    }
}
