using Store.Application.Messaging;
using Store.Application.Products.Dtos;
using Store.Application.Products.Qureies;
using Store.Application.Products.Specifications;
using Store.Domain.Common;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.Products.Queries.Handlers;

public class GetPagedProductsQueryHandler(IRepository<Product> repository) :
    IQueryHandler<GetPagedProductsQuery, Result<PagedResult<GetAllProductsResponse>>>
{
    public async Task<Result<PagedResult<GetAllProductsResponse>>> Handle(GetPagedProductsQuery query, CancellationToken ct = default)
    {
        var countSpec = new ProductsPagedSpecification(query.Search, query.BrandId, query.TypeId);
        var listSpec = new ProductsPagedSpecification( query.Search, query.BrandId, query.TypeId, query.PageNumber, query.PageSize, query.ProductStoreField, query.IsDescending);

        var totalCount = await repository.CountAsync(countSpec, ct);
        var items = await repository.ListAsync(listSpec, ct);

        return Result<PagedResult<GetAllProductsResponse>>.Success(new PagedResult<GetAllProductsResponse>(items, totalCount));

    }
}
