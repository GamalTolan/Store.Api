using Mapster;
using Microsoft.EntityFrameworkCore;
using Store.Application.Products;
using Store.Application.Products.Dtos;
using Store.Infrastructure.DbContexts;

namespace Store.Infrastructure.Queries;

public class ProductQueryService(StoreDbContext context) : IProductQueryService
{
    public async Task<IReadOnlyList<GetAllProductsResponce>> GetAllProductsAsync(CancellationToken ct = default)
    {
        return await context.Products.AsNoTracking().
            ProjectToType<GetAllProductsResponce>().ToListAsync(ct);
    }

    public async Task<GetByIdProductsResponce> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await context.Products
            .AsNoTracking()
            .Where(p=>p.Id==id)
            .ProjectToType<GetByIdProductsResponce>().FirstOrDefaultAsync(ct);
    }
}
