using Store.Application.DeliveryMethods.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.DeliveryMethods.Queries;

public class GetDeliveryMethodsQuery :IQuery<Result<IReadOnlyList<DeliveryMethodResponse>>>
{

}
