using Store.Application.Products.Dtos;
using Store.Application.Products.Specifications;
using Store.Domain.Common;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Products.Quries;

public class GetAllProductsQuery(IRepository<Product> productRepository)
{
    public async Task<Result<IReadOnlyList<GetAllProductsResponce>>> ExecuteAsync(CancellationToken ct = default)
    {
        var products = await productRepository.ListAsync(new ProductsListSpecification(), ct);
        return  Result<IReadOnlyList<GetAllProductsResponce>>.Success(products);
    }

}
