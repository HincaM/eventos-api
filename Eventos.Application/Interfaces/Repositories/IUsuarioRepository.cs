using Eventos.Domain.Entities;

namespace Eventos.Application.Interfaces.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByUsernameAsync(string username, CancellationToken cancellationToken);
}
