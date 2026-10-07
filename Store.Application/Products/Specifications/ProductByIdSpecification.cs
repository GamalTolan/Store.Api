using Store.Application.Products.Dtos;
using Store.Application.Specifications;
using Store.Domain.Entities;

namespace Store.Application.Products.Specifications;

public class ProductByIdSpecification : Specification<Product, GetByIdProductsResponce>
{
    public ProductByIdSpecification(Guid id)
    {
        Query.Where(product => product.Id == id)
             .Select(product => new GetByIdProductsResponce(
                 product.Id,
                 product.Name,
                 product.Description,
                 product.Price,
                 product.Brand.Name,
                 product.ProductType.Name,
                 product.PictureUrl));

    }
}
