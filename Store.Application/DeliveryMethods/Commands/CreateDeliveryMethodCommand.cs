using Store.Application.DeliveryMethods.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.DeliveryMethods.Commands
{
    public record CreateDeliveryMethodCommand (
        string Name,
        decimal Price,
        string EstimatedDeliveryTime,
        string? Description = null,
        bool IsAvailable = true,
        int DisplayOrder = 0) : ICommand<Result<DeliveryMethodResponse>>;
    
    
}
