using Store.Application.Messaging;
using Store.Application.Products.Dtos;
using Store.Application.Products.Specifications;
using Store.Domain.Common;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Products.Queries.Handlers;

public class GetAllProductsQueryHandler(IRepository<Product> repository) : 
    IQueryHandler<GetAllProductsQuery,Result<IReadOnlyList<GetAllProductsResponse>>>
{
    public async Task<Result<IReadOnlyList<GetAllProductsResponse>>> Handle(GetAllProductsQuery query, CancellationToken ct = default)
    {
        var products = await repository.ListAsync(new ProductsListSpecification(), ct);
        return Result<IReadOnlyList<GetAllProductsResponse>>.Success(products); 
    }
}
