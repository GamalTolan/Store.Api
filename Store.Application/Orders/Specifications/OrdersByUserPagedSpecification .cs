using Store.Application.Messaging;
using Store.Application.Specifications;
using Store.Domain.Entities;

namespace Store.Application.Orders.Specifications;

public class OrdersByUserPagedSpecification : Specification<Order>
{
    public OrdersByUserPagedSpecification(Guid userId, int pageNumber, int pageSize)
    {
        Query
            .Where(o => o.UserId == userId)
            .Include(o => o.Items)                 
            .OrderByDescending(o => o.CreatedAt)   
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);
    }
}
