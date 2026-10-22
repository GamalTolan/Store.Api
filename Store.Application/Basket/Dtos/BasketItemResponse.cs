using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Basket.Dtos;

public record BasketItemResponse(
    Guid ProductId,
    string ProductName,
    string PictureUrl,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal

    ) 
{

}
