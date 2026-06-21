using Eventos.Domain.Entities;

namespace Eventos.Application.Interfaces.Repositories;

public interface IEventoRepository
{
    Task<Evento?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<List<Evento>> GetActivosPorVenueAsync(int venueId, CancellationToken cancellationToken);

    Task<List<Evento>> ListAsync(EventoFiltro filtro, CancellationToken cancellationToken);

    Task AddAsync(Evento evento, CancellationToken cancellationToken);

    Task<int> MarcarVencidosComoCompletadosAsync(DateTime ahora, CancellationToken cancellationToken);
}
