namespace Store.Api.Models;

public sealed record CreateOrderRequest(
    Guid DeliveryMethodId,
    Guid ShippingAddressId);
