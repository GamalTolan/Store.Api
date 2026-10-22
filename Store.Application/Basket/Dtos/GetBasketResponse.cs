using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Basket.Dtos;

public record GetBasketResponse(
    Guid BuyerId,
    List<BasketItemResponse> Items,
    int TotalItems,
    decimal SubTotal
    )
{
   public static GetBasketResponse From(Store.Domain.Entities.Basket basket)
    {
        return new(
            basket.BuyerId,
            basket.Items.Select(item => new BasketItemResponse
            (
                item.ProductId,
                item.ProductName,
                item.PictureUrl,
                item.UnitPrice,
                item.Quantity,
                item.LineTotal
            )).ToList(),
            basket.TotalItems,
            basket.SubTotal
            );
        
    }
}
