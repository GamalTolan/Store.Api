using Store.Application.Basket.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;

namespace Store.Application.Basket.Commands;

public record RemoveBasketItemeCommand(Guid BuyerId,Guid ProductId) :ICommand<Result<GetBasketResponse>>
{
}
