using Store.Domain.Entities;
using Store.Infrastructure.DbContexts;
using Store.Infrastructure.Seeding.Data.Models;

namespace Store.Infrastructure.Seeding;

public class ProductSeeder(StoreDbContext context, IHttpClientFactory httpClientFactory) : IDataSeeder
{
    public int Order => 3;
    private const string ProductsUrl =
        "https://res.cloudinary.com/owipkjre/raw/upload/v1790885135/Products.json";
    public async Task SeedAsync(CancellationToken ct = default)
    {
        var httpClient = httpClientFactory.CreateClient();
        await JsonSeeder.SeedEmpityFromUrlAsync<Product, ProductSeedModel>(context.Products,ProductsUrl,
            m =>
            {
                var result = Product.Create(
                    m.Name,
                    m.Description,
                    m.PictureUrl,
                    m.Price,
                    m.BrandId,
                    m.ProductTypeId);
                if (result.IsFailure)
                    throw new InvalidOperationException(result.Error.ErrorMessage);
                return result.Value;
            },
            httpClient, ct);
    }
}