using Store.Application.Identity.Dtos;
using Store.Application.Specifications;
using Store.Domain.Entities;

namespace Store.Application.Orders.Specifications
{
    public class AddressForUserOrderSpecification : Specification<UserAddress>
    {
        public AddressForUserOrderSpecification(Guid userId, Guid addressId)
        {
            Query.Where(x => x.Id == addressId && x.UserId == userId);          
        }
    }
}
