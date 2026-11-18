using Store.Application.Orders.Dtos;
using Store.Application.Specifications;
using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Orders.Specifications;

public class AllOrdersSpecification : Specification<Order>
{
    public AllOrdersSpecification(Guid userId)
    {

        Query
            .Where(x=>x.UserId == userId)
            .OrderBy(x=>x.CreatedAt); 
                
    }
}
