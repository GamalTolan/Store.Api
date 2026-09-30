using Store.Application.Types.Dtos;
using Store.Domain.Common;

namespace Store.Application.Types.Quries;

public class GetAllTypesQuery(ITypeQueryService typeQueryService)
{
    public async Task<Result<IReadOnlyList<GetAllTypesResponse>>> ExecuteAsync(CancellationToken ct =default)
    {
        var types = await typeQueryService.GetAllAsync(ct);

        return Result<IReadOnlyList<GetAllTypesResponse>>.Success(types);

    }
}
