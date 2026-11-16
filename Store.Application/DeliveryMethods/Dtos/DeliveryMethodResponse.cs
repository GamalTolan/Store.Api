using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.DeliveryMethods.Dtos;

public record DeliveryMethodResponse(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    string EstimatedDeliveryTime,
    bool IsAvailable,
    int DisplayOrder
)
{ 
    
}
