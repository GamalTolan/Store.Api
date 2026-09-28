using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using Store.Infrastructure.DbContexts;
using System.Collections.Concurrent;

namespace Store.Infrastructure.Repositories;

public class UnitOfWork(StoreDbContext context) : IUnitOfWork
{
    private readonly ConcurrentDictionary<Type, object> _repositories = new();
    public IRepository<T> Repository<T>(T entity) where T : BaseEntity
    {
        var type = typeof(T);
        if (_repositories.TryGetValue(type, out var repo))
            return (IRepository<T>) repo;
        var newRepo = new Reposatory<T>(context);
        _repositories.TryAdd(type, newRepo);
        return newRepo;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
     => await context.SaveChangesAsync();
}
