using Store.Application.Messaging;
using Store.Application.Products.Dtos;
using Store.Application.Products.Qureies;
using Store.Application.Products.Specifications;
using Store.Domain.Common;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.Products.Queries.Handlers;

public class GetByIdProductQueryHandler(IRepository<Product> repository) : IQueryHandler<GetByIdProductQuery, Result<GetByIdProductResponse>>
{
    public async Task<Result<GetByIdProductResponse>> Handle(GetByIdProductQuery query, CancellationToken ct = default)
    {
        var product = await repository.FirstOrDefaultAsync(new ProductByIdSpecification(query.Id));


        return Result<GetByIdProductResponse>.Success(product);
    }
}
