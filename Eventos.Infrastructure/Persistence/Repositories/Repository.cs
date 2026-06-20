using Eventos.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Eventos.Infrastructure.Persistence.Repositories
{
    public class Repository<T>(EventosDbContext _context) where T: class
    {
        private DbSet<T> _elements = _context.Set<T>();

        public IQueryable<T> GetQuery() => _elements.AsNoTracking();

        public async Task Add(T entity, CancellationToken cancellationToken) 
            => await _elements.AddAsync(entity, cancellationToken);

        public void Update(T entity) => _elements.Update(entity);

        public void Delete(T entity) => _elements.Remove(entity);

        public async Task<int> SaveChanges(CancellationToken cancellationToken)
            => await _context.SaveChangesAsync(cancellationToken);
    }
}
