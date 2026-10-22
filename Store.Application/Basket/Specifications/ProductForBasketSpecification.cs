using Store.Application.Basket.Dtos;
using Store.Application.Specifications;
using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Basket.Specifications;

public class ProductForBasketSpecification : Specification<Product,ProductForBasketResponse>
{
    public ProductForBasketSpecification(Guid productId)
    {
        Query.Where(p => p.Id == productId)
            .Select(product => new ProductForBasketResponse(
            product.Id,
            product.Name,
            product.Price,
            product.PictureUrl
            ));
        
    }
}
