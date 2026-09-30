using Store.Application.Brands.Dtos;

namespace Store.Application.Brands;

public interface IBrandQueryService
{
    Task<IReadOnlyList<GetAllBrandsResponse>> GetAllsAsync(CancellationToken ct = default);
}
