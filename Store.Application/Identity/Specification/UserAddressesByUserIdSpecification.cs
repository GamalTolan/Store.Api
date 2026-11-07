using Store.Application.Identity.Dtos;
using Store.Application.Specifications;
using Store.Domain.Entities;

namespace Store.Application.Identity.Specification;

public class UserAddressesByUserIdSpecification : Specification<UserAddress, UserAddressResponse>
{
    public UserAddressesByUserIdSpecification(Guid userId)
    {
        Query.Where(x => x.UserId == userId)
            .Select(x => new UserAddressResponse(
                x.Id,
                x.RecipientFirstName,
                x.RecipientLastName,
                x.PhoneNumber,
                x.Country,
                x.City,
                x.Street,
                x.IsDefaultShipping
                )).OrderByDescending(a => a.IsDefaultShipping);


    }
}
