using Store.Application.Messaging;
using Store.Application.Products.Dtos;
using Store.Application.Products.Enums;
using Store.Domain.Common;
using Store.Domain.Reposirories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Products.Qureies;

public sealed record GetPagedProductsQuery
    ( 
        int PageNumber = 1,
        int PageSize = 5 , 
        string? Search= null,
        Guid? BrandId = null,
        Guid? TypeId = null,
        ProductStoreField ProductStoreField = ProductStoreField.Name,
        bool IsDescending = false
     
    ) :IQuery<Result<PagedResult<GetAllProductsResponse>>>
{
}
