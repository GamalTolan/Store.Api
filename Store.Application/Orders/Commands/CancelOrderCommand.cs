using Store.Application.Messaging;
using Store.Application.Orders.Dtos;
using Store.Domain.Common;

namespace Store.Application.Orders.Commands;

public record CancelOrderCommand(Guid OrderId) : ICommand<Result<OrderResponse>>
{
}
