using Store.Application.Products.Dtos;
using Store.Application.Products.Specifications;
using Store.Domain.Common;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.Products.Quries;

public class GetByIdProductQuery(IRepository<Product> productRepository)
{
    public async Task<Result<GetByIdProductsResponce>> ExecuteAsync(Guid id, CancellationToken ct = default)
    {
        var product = await productRepository.FirstOrDefultAsync(new ProductByIdSpecification(id), ct);
        if (product is null)
            return Result<GetByIdProductsResponce>.Failure(ProductErrors.NotFound);
        return Result<GetByIdProductsResponce>.Success(product);
    }
}
