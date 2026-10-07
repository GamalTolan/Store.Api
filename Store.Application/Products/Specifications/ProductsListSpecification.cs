using Store.Application.Products.Dtos;
using Store.Application.Specifications;
using Store.Domain.Entities;

namespace Store.Application.Products.Specifications;

public class ProductsListSpecification : Specification<Product, GetAllProductsResponce>
{
    public ProductsListSpecification()
    {
        Query.Select(product => new GetAllProductsResponce(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Brand.Name,
            product.ProductType.Name,
            product.PictureUrl
        )).OrderBy(p => p.CreatedAt).ThenBy(p => p.Price);



    }
    
}
