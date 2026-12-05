using Store.Application.DeliveryMethods.Dtos;
using Store.Application.DeliveryMethods.Specifications;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.DeliveryMethods.Queries.Handlers;

public class GetDeliveryMethodByIdQueryHandler(IReadRepository<DeliveryMethod> repository) : IQueryHandler<GetDeliveryMethodByIdQuery, Result<DeliveryMethodResponse>>
{
    public async Task<Result<DeliveryMethodResponse>> Handle(GetDeliveryMethodByIdQuery query, CancellationToken ct = default)
    {
        var deliveryMethod = await repository.FirstOrDefaultAsync(new DeliveryMethodByIdSpecification(query.Id));
        if (deliveryMethod is null)
            return Result<DeliveryMethodResponse>.Failure(DeliveryMethodErrors.NotFound);
        return Result<DeliveryMethodResponse>.Success(deliveryMethod);
    }
}