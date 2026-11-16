using Store.Application.DeliveryMethods.Dtos;
using Store.Application.Specifications;
using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.DeliveryMethods.Specifications;

public class DeliveryMethodByIdSpecification : Specification<DeliveryMethod,DeliveryMethodResponse>
{
	public DeliveryMethodByIdSpecification(Guid id) 
	{
		Query
			.Where(x => x.Id == id)
            .Select(x => new DeliveryMethodResponse(
				x.Id,
				x.Name,
				x.Description,
				x.Price,
				x.EstimatedDeliveryTime,
				x.IsAvailable,
				x.DisplayOrder
			));

    }
}
