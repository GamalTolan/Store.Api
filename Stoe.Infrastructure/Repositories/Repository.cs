using Microsoft.EntityFrameworkCore;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using Store.Domain.Specifications;
using Store.Infrastructure.DbContexts;
using Store.Infrastructure.Specifications;

namespace Store.Infrastructure.Repositories
{
    public class Repository<T>(StoreDbContext context) : IRepository<T> where T : BaseEntity
    {
        private readonly DbSet<T> _dbSet = context.Set<T>();

       

        public async Task<bool> AnyAsync(ISpecification<T> specification, CancellationToken ct = default)
        {
            return await SpecificationEvaluator.GetQuery(specification, _dbSet).AnyAsync(ct);
        }

        public async Task<int> CountAsync(ISpecification<T> specification, CancellationToken ct = default)
        {
            return await SpecificationEvaluator.GetCountQuery(specification, _dbSet).CountAsync(ct);
        }


        public async Task<T?> FirstOrDefaultAsync(ISpecification<T> specification, CancellationToken ct = default)
        {
            return await SpecificationEvaluator.GetQuery(specification, _dbSet).FirstOrDefaultAsync(ct);
        }

        public async Task<TResult?> FirstOrDefaultAsync<TResult>(ISpecification<T, TResult> specification, CancellationToken ct = default)
        {
            return await SpecificationEvaluator.GetQuery(specification, _dbSet).FirstOrDefaultAsync(ct);
        }


        public async Task<IReadOnlyList<T>> ListAsync(ISpecification<T> specification, CancellationToken ct = default)
        {
            return await SpecificationEvaluator.GetQuery(specification, _dbSet).ToListAsync(ct);
        }

        public async Task<IReadOnlyList<TResult>> ListAsync<TResult>(ISpecification<T, TResult> specification, CancellationToken ct = default)
        {
            return await SpecificationEvaluator.GetQuery(specification, _dbSet).ToListAsync(ct);
        }
        public void Add(T entity)
        => _dbSet.Add(entity);

        public void Update(T entity)
         => _dbSet.Update(entity);

        public void Delete(T entity)
        => _dbSet.Remove(entity);

        public  async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
           return await _dbSet.FindAsync(id ,ct);  
        }
        

        public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbSet.AsNoTracking().ToListAsync();
        }
    }
}
