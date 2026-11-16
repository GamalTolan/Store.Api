using Store.Application.DeliveryMethods.Dtos;
using Store.Application.Specifications;
using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.DeliveryMethods.Specifications;

public class AllDeliveryMethodsSpecification : Specification<DeliveryMethod , DeliveryMethodResponse>
{
    public AllDeliveryMethodsSpecification()
    {
        Query
            .Select(x => new DeliveryMethodResponse(
                x.Id,
                x.Name,
                x.Description,
                x.Price,
                x.EstimatedDeliveryTime,
                x.IsAvailable,
                x.DisplayOrder
            ))
            .OrderBy(x => x.DisplayOrder)
            .Where(x => x.IsAvailable);

    }
}
