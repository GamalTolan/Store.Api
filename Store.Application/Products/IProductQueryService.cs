using Store.Application.Products.Dtos;

namespace Store.Application.Products;

public interface IProductQueryService
{
    Task<IReadOnlyList<GetAllProductsResponce>> GetAllProductsAsync(CancellationToken ct = default);
    Task<GetByIdProductsResponce> GetByIdAsync(Guid id, CancellationToken ct = default);
}
