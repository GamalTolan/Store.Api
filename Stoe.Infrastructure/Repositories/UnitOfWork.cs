using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using Store.Infrastructure.DbContexts;
using System.Collections.Concurrent;

namespace Store.Infrastructure.Repositories;

public class UnitOfWork(StoreDbContext context) : IUnitOfWork
{
    private readonly ConcurrentDictionary<Type, object> _repositories = new();
    
    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
     => await context.SaveChangesAsync();
}
