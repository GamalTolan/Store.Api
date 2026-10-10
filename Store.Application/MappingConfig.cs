using Mapster;
using Store.Application.Brands.Dtos;
using Store.Application.Products.Dtos;
using Store.Application.Types.Dtos;
using Store.Domain.Entities;

namespace Store.Application;

public class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Product, GetAllProductsResponce>()
            .Map(dest => dest.BrndName, src => src.Brand.Name)
            .Map(dest => dest.TypeName, src => src.ProductType.Name);

        config.NewConfig<Product, GetByIdProductResponce>()
            .Map(dest => dest.BrndName, src => src.Brand.Name)
            .Map(dest => dest.TypeName, src => src.ProductType.Name);

        config.NewConfig<ProductType, GetAllTypesResponce>();
        config.NewConfig<Brand, GetAllBrandsResponce>();
    }
}
