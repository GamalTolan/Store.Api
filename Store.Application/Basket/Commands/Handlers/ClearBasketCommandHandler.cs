using Store.Application.Basket.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Basket.Commands.Handlers;

public class ClearBasketCommandHandler(IBasketStore basketStore) : ICommandHandler<ClearBasketCommand, Result<GetBasketResponse>>
{
    public async Task<Result<GetBasketResponse>> HandleAsync(ClearBasketCommand command, CancellationToken ct = default)
    {

        var basket = await basketStore.GetOrCreateAsync(
            command.BuyerId, ct);

        var clearResult = basket.Clear();

        if (clearResult.IsFailure)
            return Result<GetBasketResponse>.Failure(clearResult.Error);

        await basketStore.SaveAsync(basket, ct);

        return Result<GetBasketResponse>.Success(
            GetBasketResponse.From(basket));

    }
}
