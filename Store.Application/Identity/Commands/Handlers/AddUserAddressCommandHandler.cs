using Store.Application.Commons.Interfaces;
using Store.Application.Identity.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Commands.Handlers;

public class AddUserAddressCommandHandler
    (ICurrentUserService currentUser, IRepository<UserAddress> addressRepo , IUnitOfWork unitOfWork)
    : ICommandHandler<AddUserAddressCommand, Result<UserAddressResponse>>
{
    public async Task<Result<UserAddressResponse>> HandleAsync(AddUserAddressCommand command, CancellationToken ct = default)
    {
       var userId = currentUser.Id;
        if (userId is null)
            return Result<UserAddressResponse>.Failure(IdentityErrors.InvalidCredentials);

        var createResult = UserAddress.Create(
            Guid.NewGuid(),
            userId.Value,
            command.RecipientFirstName,
            command.RecipientLastName,
            command.PhoneNumber,
            command.Country,
            command.City,
            command.Street,
            command.IsDefaultShipping
        );

        if (createResult.IsFailure)
            return Result<UserAddressResponse>.Failure(createResult.Error);

        var address = createResult.Value;
        addressRepo.Add(address);
        await unitOfWork.SaveChangesAsync(ct);

        return Result<UserAddressResponse>.Success(new UserAddressResponse(
              address.Id,
              address.RecipientFirstName,
              address.RecipientLastName,
              address.PhoneNumber,
              address.Country,
              address.City,
              address.Street,
              address.IsDefaultShipping
        )); 
    }
}
