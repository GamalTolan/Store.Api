using Store.Domain.Entities;

namespace Store.Application.Orders.Dtos;

public class OrderMapping
{
    public static OrderResponse Response(Order order)
    {
        return new OrderResponse(
            order.Id,
            order.UserId,
            order.Status.ToString(),
            order.DeliveryMethodId,
            order.DeliveryMethodName,
            order.DeliveryMethodPrice,
            order.DeliveryMethodEstimatedTime,
            new ShippingAddressResponse(
                order.ShippingRecipientFirstName,
                order.ShippingRecipientLastName,
                order.ShippingPhoneNumber,
                order.ShippingCountry,
                order.ShippingCity,
                order.ShippingStreet
                ),
            order.SubTotal,
            order.ShippingCost,
            order.Total,
            order.Items.Select(i => new OrderItemResponse(
                i.Id,
                new ProductItemOrderedResponse(
                    i.ItemOrdered.ProductId,
                    i.ItemOrdered.ProductName,
                    i.ItemOrdered.PictureUrl,
                    i.ItemOrdered.UnitPrice),
                i.Quantity,
                i.LineTotal)).ToList());

    }
}
