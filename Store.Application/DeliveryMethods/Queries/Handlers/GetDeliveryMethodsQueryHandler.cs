using Store.Application.DeliveryMethods.Dtos;
using Store.Application.DeliveryMethods.Specifications;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.DeliveryMethods.Queries.Handlers;

public class GetDeliveryMethodsQueryHandler(IReadRepository<DeliveryMethod> repository) : IQueryHandler<GetDeliveryMethodsQuery, Result<IReadOnlyList<DeliveryMethodResponse>>>
{
    public async Task<Result<IReadOnlyList<DeliveryMethodResponse>>> Handle(GetDeliveryMethodsQuery query, CancellationToken ct = default)
    {
        var items = await repository.ListAsync(new AllDeliveryMethodsSpecification(), ct);
        return Result<IReadOnlyList<DeliveryMethodResponse>>.Success(items);

    }
}
