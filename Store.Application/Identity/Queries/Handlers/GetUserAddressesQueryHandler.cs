using Store.Application.Commons.Interfaces;
using Store.Application.Identity.Dtos;
using Store.Application.Identity.Specification;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Queries.Handlers
{
    public class GetUserAddressesQueryHandler
        (ICurrentUserService currentUserService , IReadRepository<UserAddress> addressRepository) 
        : IQueryHandler<GetUserAddressesQuery, Result<IReadOnlyList<UserAddressResponse>>>
    {
        public async Task<Result<IReadOnlyList<UserAddressResponse>>> Handle(GetUserAddressesQuery query, CancellationToken ct = default)
        {
            var userId = currentUserService.Id;
            if(userId is null)
                return Result<IReadOnlyList<UserAddressResponse>>.Failure(IdentityErrors.InvalidCredentials);

            var addresses = await addressRepository.ListAsync(new UserAddressesByUserIdSpecification(userId.Value), ct);
            return Result<IReadOnlyList<UserAddressResponse>>.Success(addresses);
        }
    }
}
