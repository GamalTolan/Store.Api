using Store.Application.Messaging;
using Store.Application.Orders.Dtos;
using Store.Domain.Common;

namespace Store.Application.Orders.Queries;

public sealed record GetOrderByIdQuery(Guid OrderId) : IQuery<Result<OrderResponse>>;
