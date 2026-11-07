using Store.Application.Identity.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Commands;

public record AddUserAddressCommand(
    string RecipientFirstName,
    string RecipientLastName,
    string PhoneNumber,
    string Country,
    string City,
    string Street,
    bool IsDefaultShipping
) : ICommand<Result<UserAddressResponse>>
{
}   

