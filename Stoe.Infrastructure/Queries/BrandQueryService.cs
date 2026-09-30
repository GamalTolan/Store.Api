using Mapster;
using Microsoft.EntityFrameworkCore;
using Store.Application.Brands;
using Store.Application.Brands.Dtos;
using Store.Infrastructure.DbContexts;

namespace Store.Infrastructure.Queries;

public class BrandQueryService(StoreDbContext context) : IBrandQueryService
{
    public async Task<IReadOnlyList<GetAllBrandsResponse>> GetAllsAsync(CancellationToken ct = default)
    {
        return await context.Brands.AsNoTracking().ProjectToType<GetAllBrandsResponse>().ToListAsync(ct);
    }
}
