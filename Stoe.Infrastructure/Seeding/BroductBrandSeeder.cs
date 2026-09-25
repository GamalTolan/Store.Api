using Store.Domain.Entities;
using Store.Infrastructure.DbContexts;
using Store.Infrastructure.Seeding.Data;
using Store.Infrastructure.Seeding.Data.Models;

namespace Store.Infrastructure.Seeding;

public class BroductBrandSeeder(StoreDbContext context) : IDataSeeder
{
    public int Order => 1;

    public async Task SeedAsync(CancellationToken ct = default)
    {
        await JsonSeeder.SeedEmpityAsync<Brand, ProductBrandSeedModel>(context.Brands, "Brands.json", b => Brand.Create(b.Id, b.Name), ct);
    }
}
