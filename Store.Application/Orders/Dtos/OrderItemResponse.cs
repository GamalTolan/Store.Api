namespace Store.Application.Orders.Dtos;

public sealed record ProductItemOrderedResponse(
 Guid ProductId,
 string ProductName,
 string PictureUrl,
 decimal UnitPrice);

public sealed record OrderItemResponse(
    Guid Id,
    ProductItemOrderedResponse ItemOrdered,
    int Quantity,
    decimal LineTotal);
