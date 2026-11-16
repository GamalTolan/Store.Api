using Store.Application.DeliveryMethods.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;

namespace Store.Application.DeliveryMethods.Commands;

public sealed record UpdateDeliveryMethodCommand(
    Guid Id,
    string Name,
    decimal Price,
    string EstimatedDeliveryTime,
    string? Description = null,
    bool IsAvailable = true,
    int DisplayOrder = 0) : ICommand<Result<DeliveryMethodResponse>>;