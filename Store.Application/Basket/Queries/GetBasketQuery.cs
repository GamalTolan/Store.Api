using Store.Application.Basket.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Basket.Queries;

public record GetBasketQuery(Guid BuyerId) :IQuery<Result<GetBasketResponse>>
{
}
