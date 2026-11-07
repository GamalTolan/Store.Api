using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Dtos;

public record UserAddressResponse(
    Guid Id,
    string RecipientFirstName,
    string RecipientLastName,
    string PhoneNumber,
    string Country,
    string City,
    string Street,
    bool IsDefaultShipping
    );
