using Store.Application.Products.Dtos;
using Store.Application.Specifications;
using Store.Domain.Entities;

namespace Store.Application.Products.Specifications;

public class ProductByIdSpecification : Specification<Product, GetByIdProductResponse>
{
    public ProductByIdSpecification(Guid id)
    {
        Query.Where(product => product.Id == id)
             .Select(product => new GetByIdProductResponse(
                 product.Id,
                 product.Name,
                 product.Description,
                 product.Price,
                 product.Brand.Name,
                 product.ProductType.Name,
                 product.PictureUrl));

    }
}
