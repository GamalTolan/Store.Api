using Store.Application.Products.Dtos;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Products.Quries;

public class GetAllProductsQuery(IProductQueryService productQueryService)
{
    public async Task<Result<IReadOnlyList<GetAllProductsResponce>>> ExecuteAsync(CancellationToken ct = default)
    {
        var products = await productQueryService.GetAllProductsAsync(ct);
        return  Result<IReadOnlyList<GetAllProductsResponce>>.Success(products);
    }

}
