using Store.Application.Specifications;
using Store.Domain.Entities;

namespace Store.Application.Orders.Specifications;

public class OrderByUserSpecification : Specification<Order>
{
    public OrderByUserSpecification(Guid userId, Guid orderId)
    {
        Query.Where(o => o.UserId == userId && o.Id == orderId).Include(o => o.Items);

    }
}
