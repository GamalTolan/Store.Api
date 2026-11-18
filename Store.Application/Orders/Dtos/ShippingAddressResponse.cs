namespace Store.Application.Orders.Dtos;

public record class ShippingAddressResponse(
    string RecipientFirstName,
    string RecipientLastName,
    string PhoneNumber,
    string Country,
    string City,
    string Street);



