using Store.Application.Commons.Interfaces;
using Store.Application.Messaging;
using Store.Application.Orders.Dtos;
using Store.Application.Orders.Specifications;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.Orders.Queries.Handlers;

public class GetMyOrdersPagedQueryHandler(
    IReadRepository<Order> orderRepository,
    ICurrentUserService currentUser)
    : IQueryHandler<GetMyOrdersPagedQuery, Result<PagedResult<OrderResponse>>>
{
    public async Task<Result<PagedResult<OrderResponse>>> Handle(
        GetMyOrdersPagedQuery query,
        CancellationToken ct = default)
    {
        if (currentUser.Id == Guid.Empty)
            return Result<PagedResult<OrderResponse>>.Failure(OrderErrors.Unauthorized);

       
        var totalCount = await orderRepository.CountAsync(
            new AllOrdersSpecification(currentUser.Id.Value), ct);

        var orders = await orderRepository.ListAsync(
            new OrdersByUserPagedSpecification(currentUser.Id.Value, query.PageNumber, query.PageSize), ct);

        var items = orders.Select(OrderMapping.Response).ToList();

        return Result<PagedResult<OrderResponse>>.Success(
            new PagedResult<OrderResponse>(items, totalCount));
    }
}