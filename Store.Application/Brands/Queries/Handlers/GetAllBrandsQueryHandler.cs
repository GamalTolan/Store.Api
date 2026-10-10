using Store.Application.Brands.Dtos;
using Store.Application.Brands.Specificartion;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.Brands.Queries.Handlers;

public class GetAllBrandsQueryHandler(IRepository<Brand> repository) : IQueryHandler<GetAllBrandsQuery, Result<IReadOnlyList<GetAllBrandsResponce>>>
{
    public async Task<Result<IReadOnlyList<GetAllBrandsResponce>>> Handle(GetAllBrandsQuery query, CancellationToken ct = default)
    {
        var brands = await repository.ListAsync(new BrandsListSpecification(), ct);
        return Result<IReadOnlyList<GetAllBrandsResponce>>.Success(brands);
    }
}
