using Store.Application.DeliveryMethods.Dtos;
using Store.Application.Specifications;
using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.DeliveryMethods.Specifications;

public class DeliveryMethodByNameSpecification :Specification<DeliveryMethod,DeliveryMethodResponse>
{
    public DeliveryMethodByNameSpecification(string name, Guid? excludeId = null)
    {
        var normalized = name.Trim();
        Query.Where(m => m.Name == normalized);

        if (excludeId.HasValue)
            Query.Where(m => m.Id != excludeId.Value);
    }
}
