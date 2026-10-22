using Store.Application.Basket.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Basket.Commands;

public record UpdateBasketItemQuantityCommand(Guid BuyerId , Guid ProductId, int Quantity) :ICommand<Result<GetBasketResponse>>
{
}
