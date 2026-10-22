using Store.Application.Messaging;
using Store.Application.Products.Dtos;
using Store.Application.Products.Specifications;
using Store.Domain.Common;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Products.Queries;

public class GetAllProductsQuery() : IQuery<Result<IReadOnlyList<GetAllProductsResponse>>>
{ 

}
