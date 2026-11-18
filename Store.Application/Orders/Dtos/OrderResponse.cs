using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Orders.Dtos;

public sealed record OrderResponse(
    Guid Id,
    Guid UserId,
    string Status,
    Guid DeliveryMethodId,
    string DeliveryMethodName,
    decimal DeliveryMethodPrice,
    string DeliveryMethodEstimatedTime,
    ShippingAddressResponse ShippingAddress,
    decimal SubTotal,
    decimal ShippingCost,
    decimal Total,
    IReadOnlyList<OrderItemResponse> Items);