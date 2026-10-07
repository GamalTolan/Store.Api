using Store.Application.Brands.Dtos;
using Store.Application.Brands.Specificartion;
using Store.Domain.Common;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Brands.Queries;

public class GetAllBrandsQuery(IRepository<Brand> brandRepository)
{
    public async Task<Result<IReadOnlyList<GetAllBrandsResponse>>> ExecuteAsync(CancellationToken ct = default)
    {
        var brands = await brandRepository.ListAsync(new BrandsListSpecification(), ct);
        return Result<IReadOnlyList<GetAllBrandsResponse>>.Success(brands);
    }
}
