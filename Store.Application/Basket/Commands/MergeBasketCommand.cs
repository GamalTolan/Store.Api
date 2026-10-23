using Store.Application.Basket.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Basket.Commands;

public record MergeBasketCommand(Guid BuyerId,Guid AnonymousBuyerId) : ICommand<Result<GetBasketResponse>>
{
}
