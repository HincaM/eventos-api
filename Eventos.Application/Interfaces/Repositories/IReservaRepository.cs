using Eventos.Domain.Entities;

namespace Eventos.Application.Interfaces.Repositories;

public interface IReservaRepository
{
    Task<Reserva?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<List<Reserva>> ListAsync(ReservaFiltro filtro, CancellationToken cancellationToken);

    Task<int> GetCantidadOcupadaAsync(Guid eventoId, CancellationToken cancellationToken);

    Task<int> GetCantidadConfirmadaAsync(Guid eventoId, CancellationToken cancellationToken);

    Task<bool> ExistsCodigoReservaAsync(string codigo, CancellationToken cancellationToken);

    Task AddAsync(Reserva reserva, CancellationToken cancellationToken);

    Task UpdateAsync(Reserva reserva, CancellationToken cancellationToken);
}
