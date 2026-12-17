namespace Store.Api.Models;

public sealed record AddUserAddressRequest(
    string RecipientFirstName,
    string RecipientLastName,
    string PhoneNumber,
    string Country,
    string City,
    string Street,
    bool IsDefaultShipping = false);
