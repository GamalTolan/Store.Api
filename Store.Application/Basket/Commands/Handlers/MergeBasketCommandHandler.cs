using Store.Application.Basket.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Repositories;

namespace Store.Application.Basket.Commands.Handlers;

public class MergeBasketCommandHandler(IBasketStore basketStore) : ICommandHandler<MergeBasketCommand, Result<GetBasketResponse>>
{
    public async Task<Result<GetBasketResponse>> HandleAsync(MergeBasketCommand command, CancellationToken ct = default)
    {
        if (command.AnonymousBuyerId == Guid.Empty)
            return Result<GetBasketResponse>.Failure(BasketError.AnonymousBuyerRequird);

        var anonymousBasket = await basketStore.GetAsync(command.AnonymousBuyerId, ct);
        if (anonymousBasket is null || anonymousBasket.Items.Count == 0)
            return Result<GetBasketResponse>.Failure(BasketError.ItemNotFound);

        var basket = await basketStore.GetOrCreateAsync(command.BuyerId, ct);

        var mergeResult = basket.Merge(anonymousBasket);
        if (mergeResult.IsFailure)
            return Result<GetBasketResponse>.Failure(mergeResult.Error);
        await basketStore.SaveAsync(basket, ct);
        await basketStore.DeleteAsync(command.AnonymousBuyerId, ct);
        return Result<GetBasketResponse>.Success(GetBasketResponse.From(basket));



    }
}
