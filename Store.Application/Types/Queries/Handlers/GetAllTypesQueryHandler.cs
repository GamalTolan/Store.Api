using Store.Application.Messaging;
using Store.Application.Types.Dtos;
using Store.Application.Types.Specifications;
using Store.Domain.Common;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.Types.Queries.Handlers;

public class GetAllTypesQueryHandler(IRepository<ProductType> repository) : IQueryHandler<GetAllTypesQuery, Result<IReadOnlyList<GetAllTypesResponse>>>
{
    public async Task<Result<IReadOnlyList<GetAllTypesResponse>>> Handle(GetAllTypesQuery query, CancellationToken ct = default)
    {
        var types =await repository.ListAsync(new TypesListSpecification(), ct);
        return Result<IReadOnlyList<GetAllTypesResponse>>.Success(types);
    }
}
