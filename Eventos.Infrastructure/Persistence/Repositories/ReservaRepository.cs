using Eventos.Application.Interfaces.Repositories;
using Eventos.Domain.Entities;
using Eventos.Domain.Enums;
using Eventos.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Eventos.Infrastructure.Persistence.Repositories;

public class ReservaRepository(EventosDbContext dbContext) : IReservaRepository
{
    public Task<Reserva?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Reservas.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public Task<int> GetCantidadOcupadaAsync(Guid eventoId, CancellationToken cancellationToken) =>
        dbContext.Reservas.AsNoTracking()
            .Where(r => r.EventoId == eventoId &&
                (r.Estado == EstadoReserva.PendientePago ||
                 r.Estado == EstadoReserva.Confirmada ||
                 (r.Estado == EstadoReserva.Cancelada && r.EsPerdida)))
            .SumAsync(r => r.Cantidad, cancellationToken);

    public Task<int> GetCantidadConfirmadaAsync(Guid eventoId, CancellationToken cancellationToken) =>
        dbContext.Reservas.AsNoTracking()
            .Where(r => r.EventoId == eventoId && r.Estado == EstadoReserva.Confirmada)
            .SumAsync(r => r.Cantidad, cancellationToken);

    public Task<bool> ExistsCodigoReservaAsync(string codigo, CancellationToken cancellationToken) =>
        dbContext.Reservas.AsNoTracking()
            .AnyAsync(r => r.CodigoReserva == codigo, cancellationToken);

    public async Task AddAsync(Reserva reserva, CancellationToken cancellationToken)
    {
        await dbContext.Reservas.AddAsync(reserva, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Reserva reserva, CancellationToken cancellationToken)
    {
        dbContext.Reservas.Update(reserva);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
