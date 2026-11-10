using Store.Application.Basket.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Basket.Commands.Handlers;

public class RemoveBasketItemeCommandHandler(IBasketStore basketStore) : ICommandHandler<RemoveBasketItemeCommand, Result<GetBasketResponse>>
{
    public async Task<Result<GetBasketResponse>> HandleAsync(RemoveBasketItemeCommand command, CancellationToken ct = default)
    {
        var basket = await basketStore.GetOrCreateAsync(command.BuyerId, ct);
        var removeResult = basket.RemoveItem(command.ProductId);
        if (removeResult.IsFailure)
            return Result<GetBasketResponse>.Failure(removeResult.Error);

        await basketStore.SaveAsync(basket, ct);
        return Result<GetBasketResponse>.Success(GetBasketResponse.From(basket));
    }
}
