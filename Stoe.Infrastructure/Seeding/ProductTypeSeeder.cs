using Store.Domain.Entities;
using Store.Infrastructure.DbContexts;
using Store.Infrastructure.Seeding.Data.Models;
using Store.Infrastructure.Seeding.Data;

namespace Store.Infrastructure.Seeding;

internal class ProductTypeSeeder(StoreDbContext context) : IDataSeeder
{
    public int Order => 2;

    public async Task SeedAsync(CancellationToken ct = default)
    {
        await JsonSeeder.SeedEmpityAsync<ProductType, ProductTypeSeedModel>(context.Types, "ProductTypes.json", b => ProductType.Create(b.Id, b.Name), ct);
    }
}
