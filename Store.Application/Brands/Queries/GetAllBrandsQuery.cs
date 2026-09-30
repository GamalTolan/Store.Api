using Store.Application.Brands.Dtos;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Brands.Queries;

public class GetAllBrandsQuery(IBrandQueryService brandQueryService)
{
    public async Task<Result<IReadOnlyList<GetAllBrandsResponse>>> ExecuteAsync(CancellationToken ct = default)
    {
        var brands = await brandQueryService.GetAllsAsync(ct);
        return Result<IReadOnlyList<GetAllBrandsResponse>>.Success(brands);
    }
}
