using Store.Application.DeliveryMethods.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;

namespace Store.Application.DeliveryMethods.Queries;

public record GetDeliveryMethodByIdQuery(Guid Id) : IQuery<Result<DeliveryMethodResponse>>;