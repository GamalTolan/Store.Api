using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Basket.Dtos;

public record ProductForBasketResponse(Guid Id,
    string Name,
    decimal Price,
    string PictureUrl)
{
    
}
