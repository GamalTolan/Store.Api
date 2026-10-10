using Store.Application.Messaging;
using Store.Application.Products.Dtos;
using Store.Application.Products.Specifications;
using Store.Domain.Common;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.Products.Quries.Handlers;

public class GetByIdProductQueryHandler(IRepository<Product> repository) : IQueryHandler<GetByIdProductQuery, Result<GetByIdProductResponce>>
{
    public async Task<Result<GetByIdProductResponce>> Handle(GetByIdProductQuery query, CancellationToken ct = default)
    {
        var product = await repository.FirstOrDefultAsync(new ProductByIdSpecification(query.Id));


        return Result<GetByIdProductResponce>.Success(product);
    }
}
