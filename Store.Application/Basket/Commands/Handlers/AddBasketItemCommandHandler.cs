using Store.Application.Basket.Dtos;
using Store.Application.Basket.Specifications;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using Store.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Basket.Commands.Handlers;

public class AddBasketItemCommandHandler(IRepository<Product> productRepo, IBasketStore basketStore) : ICommandHandler<AddBasketItemCommand, Result<GetBasketResponse>>
{
    public async Task<Result<GetBasketResponse>> HandleAsync(AddBasketItemCommand command, CancellationToken ct = default)
    {
        var product = await productRepo
             .FirstOrDefaultAsync(new ProductForBasketSpecification(command.ProductId), ct);
        if (product is null)
            return Result<GetBasketResponse>.Failure(ProductErrors.NotFound);

        var basket = await basketStore.GetOrCreateAsync(command.BuyerId, ct);
        var addReslt = basket.AddItem(
            product.Id,
            product.Name,
            product.PictureUrl,
            product.Price,
            command.Quantity
            );

        if (addReslt.IsFailure)
            return Result<GetBasketResponse>.Failure(addReslt.Error);
        await  basketStore.SaveAsync(basket, ct);
        return Result<GetBasketResponse>.Success(GetBasketResponse.From(basket));
    }
}
