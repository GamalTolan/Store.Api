using Store.Application.Messaging;
using Store.Application.Orders.Dtos;
using Store.Domain.Common;
using Store.Domain.Reposirories;

namespace Store.Application.Orders.Queries;

public sealed record GetMyOrdersPagedQuery(int PageNumber = 1, int PageSize = 10)
    : IQuery<Result<PagedResult<OrderResponse>>>;