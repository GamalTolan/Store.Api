using Microsoft.EntityFrameworkCore;
using Store.Infrastructure.DbContexts;

namespace Store.Infrastructure.Seeding;

public sealed class DatabaseSeeder(StoreDbContext context ,IEnumerable<IDataSeeder> dataSeeders)
{
    public async Task SeedAllAsync(CancellationToken ct = default)
    {
        foreach (var seeder in dataSeeders.OrderBy(s => s.Order))
        {
            await seeder.SeedAsync(ct);
            await context.SaveChangesAsync(ct);
            
        }

    }


}
    
