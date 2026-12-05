using Store.Application.Commons.Interfaces;
using Store.Application.Messaging;
using Store.Application.Orders.Dtos;
using Store.Application.Orders.Specifications;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Orders.Commands.Handlers;

public class CancelOrderCommandHandler(
    ICurrentUserService currentUser,
    IRepository<Order> orderRepository,
    IUnitOfWork unitOfWork
    ) : ICommandHandler<CancelOrderCommand, Result<OrderResponse>>
{
    public async Task<Result<OrderResponse>> HandleAsync(CancelOrderCommand command, CancellationToken ct = default)
    {
        if (currentUser.Id == Guid.Empty)
            return Result<OrderResponse>.Failure(OrderErrors.Unauthorized);

        var order = await orderRepository
            .FirstOrDefaultAsync(new OrderByUserSpecification(currentUser.Id.Value, command.OrderId), ct);

        if (order is null)
            return Result<OrderResponse>.Failure(OrderErrors.NotFound);

        var cancelResult = order.Cancel();
        if (cancelResult.IsFailure)
            return Result<OrderResponse>.Failure(cancelResult.Error);

        orderRepository.Update(order);
        await unitOfWork.SaveChangesAsync(ct);

        return Result<OrderResponse>.Success(OrderMapping.Response(order));
    }
}
