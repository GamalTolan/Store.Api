using Store.Application.Types.Dtos;
using Store.Application.Types.Specifications;
using Store.Domain.Common;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.Types.Quries;

public class GetAllTypesQuery(IRepository<ProductType> repository)
{
    public async Task<Result<IReadOnlyList<GetAllTypesResponse>>> ExecuteAsync(CancellationToken ct =default)
    {
        var types = await repository.ListAsync(new TypesListSpecification(), ct);

        return Result<IReadOnlyList<GetAllTypesResponse>>.Success(types);

    }
}
