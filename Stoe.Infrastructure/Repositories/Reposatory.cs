using Microsoft.EntityFrameworkCore;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using Store.Infrastructure.DbContexts;

namespace Store.Infrastructure.Repositories
{
    public class Reposatory<T>(StoreDbContext context) : IRepository<T> where T : BaseEntity
    {
        private readonly DbSet<T> _dbSet = context.Set<T>();

        public void Add(T entity)
         => _dbSet.Add(entity);

        public void Delete(T entity)
        => entity.MarkAsDeleted();

        public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
          => await _dbSet.AsNoTracking().ToListAsync(ct);


        public async Task GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(entity => entity.Id == id, ct);

        public void Update(T entity)
         => _dbSet.Update(entity);
    }
}
