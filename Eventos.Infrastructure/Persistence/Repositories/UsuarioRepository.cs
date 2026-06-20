using Eventos.Application.Interfaces.Repositories;
using Eventos.Domain.Entities;
using Eventos.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Eventos.Infrastructure.Persistence.Repositories;

public class UsuarioRepository(EventosDbContext dbContext) : Repository<Usuario>(dbContext), IUsuarioRepository
{
    public Task<Usuario?> GetByUsernameAsync(string username, CancellationToken cancellationToken) =>
        GetQuery().FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
}
