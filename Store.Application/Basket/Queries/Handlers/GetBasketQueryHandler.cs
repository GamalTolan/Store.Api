using Store.Application.Basket.Dtos;
using Store.Application.Brands.Queries;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Basket.Queries.Handlers;

public class GetBasketQueryHandler(IBasketStore basketStore) : IQueryHandler<GetBasketQuery, Result<GetBasketResponse>>
{
    public async Task<Result<GetBasketResponse>> Handle(GetBasketQuery query, CancellationToken ct = default)
    {
        var result = await basketStore.GetOrCreateAsync(query.BuyerId,ct);
        return Result<GetBasketResponse>.Success(GetBasketResponse.From(result));
    }
}
