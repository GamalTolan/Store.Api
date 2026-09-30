using Store.Application.Products.Dtos;
using Store.Domain.Common;
using Store.Domain.Entities;

namespace Store.Application.Products.Quries;

public class GetByIdProductQuery(IProductQueryService productQueryService)
{
    public async Task<Result<GetByIdProductsResponce>> ExecuteAsync(Guid id ,CancellationToken ct = default)
    {
        var product = await productQueryService.GetByIdAsync(id,ct);
        if (product is null)
            return Result<GetByIdProductsResponce>.Failure(ProductErrors.NotFound);
        return Result<GetByIdProductsResponce>.Success(product);
    }
}
