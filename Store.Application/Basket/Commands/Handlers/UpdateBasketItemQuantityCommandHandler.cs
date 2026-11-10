using Store.Application.Basket.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Basket.Commands.Handlers;

public class UpdateBasketItemQuantityCommandHandler(IBasketStore basketStore) : ICommandHandler<UpdateBasketItemQuantityCommand, Result<GetBasketResponse>>
{
    public async Task<Result<GetBasketResponse>> HandleAsync(UpdateBasketItemQuantityCommand command, CancellationToken ct = default)
    {
        var basket = await basketStore.GetOrCreateAsync(command.BuyerId, ct);

        var updateQuantity =  basket.UpdateItemQuentity(command.ProductId, command.Quantity);
        if (updateQuantity.IsFailure)
            return Result<GetBasketResponse>.Failure(updateQuantity.Error);
        await basketStore.SaveAsync(basket, ct);
        return Result<GetBasketResponse>.Success(GetBasketResponse.From(basket));
        
    }
}
