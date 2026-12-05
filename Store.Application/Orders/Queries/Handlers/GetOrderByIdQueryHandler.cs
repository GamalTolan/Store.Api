using Store.Application.Commons.Interfaces;
using Store.Application.Messaging;
using Store.Application.Orders.Dtos;
using Store.Application.Orders.Specifications;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.Orders.Queries.Handlers;

public class GetOrderByIdQueryHandler(
    ICurrentUserService currentUser,
    IReadRepository<Order> orderRepository)
     : IQueryHandler<GetOrderByIdQuery, Result<OrderResponse>>
{
    public async Task<Result<OrderResponse>> Handle(GetOrderByIdQuery query, CancellationToken ct = default)
    {
        if (currentUser.Id == Guid.Empty)
            return Result<OrderResponse>.Failure(OrderErrors.Unauthorized);

        var order = await orderRepository.FirstOrDefaultAsync(
            new OrderByUserSpecification(currentUser.Id.Value, query.OrderId),
            ct);

        if (order is null)
            return Result<OrderResponse>.Failure(OrderErrors.NotFound);

        return Result<OrderResponse>.Success(OrderMapping.Response(order));
    }
}
