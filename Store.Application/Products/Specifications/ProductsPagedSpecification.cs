using Store.Application.Products.Dtos;
using Store.Application.Products.Enums;
using Store.Application.Specifications;
using Store.Domain.Entities;

namespace Store.Application.Products.Specifications;

public class ProductsPagedSpecification : Specification<Product, GetAllProductsResponse>
{
    public ProductsPagedSpecification
        (
          string? search = null,
          Guid? brandId = null,
          Guid? typeId = null,
          int? pageNumber = null,
          int? pageSize = null,
          ProductStoreField? productStoreField = null,
            bool isDescending = false
        )
    {
        var query = Query;
        if (!string.IsNullOrEmpty(search))
        {
            var trimmedSearch = search.Trim();
            query = query.Where(p => p.Name.Contains(trimmedSearch) || p.Description.Contains(trimmedSearch));

        }
        if (brandId.HasValue)
        {
            query = query.Where(p => p.BrandId == brandId.Value);
        }
        if (typeId.HasValue)
        {
            query = query.Where(p => p.ProductTypeId == typeId.Value);
        }
        if (pageNumber.HasValue && pageSize.HasValue)
        {
            var skip = (pageNumber.Value - 1) * pageSize.Value;

            query = query.Skip(skip).Take(pageSize.Value);
            

        }
        if (productStoreField is ProductStoreField storeField)
        {
            ApplaySort(query, storeField, isDescending);

        }
        query.Select(p => new GetAllProductsResponse(
               p.Id,
               p.Name,
               p.Description,
               p.Price,
               p.Brand.Name,
               p.ProductType.Name,
               p.PictureUrl
           ));

    }

    private void ApplaySort(ISpecificationBuilder<Product, GetAllProductsResponse> query, ProductStoreField storeField, bool isDescending)
    {
        switch (storeField)
        {
            case ProductStoreField.Name:
                if (isDescending)
                    query.OrderByDescending(p => p.Name);
                else
                    query.OrderBy(p => p.Name);
                break;
            case ProductStoreField.Price:
                if (isDescending)
                    query.OrderByDescending(p => p.Price).ThenBy(p => p.Name);
                else
                    query.OrderBy(p => p.Price).ThenBy(p => p.Name);
                break;
            case ProductStoreField.Brand:
                if (isDescending)
                    query.OrderByDescending(p => p.Brand.Name).ThenBy(p => p.Name);
                else
                    query.OrderBy(p => p.Brand.Name).ThenBy(p => p.Name);
                break;
            case ProductStoreField.Type:
                if (isDescending)
                    query.OrderByDescending(p => p.ProductType.Name).ThenBy(p => p.Name);
                else
                    query.OrderBy(p => p.ProductType.Name).ThenBy(p => p.Name);
                break;

            default:
                query.OrderBy(p => p.Name);
                break;

        }
    }
}
