using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using Store.Application.Brands.Queries;
using Store.Application.Products;
using Store.Application.Products.Quries;
using Store.Application.Types.Quries;

namespace Store.Application;

public static class DependancyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection service)
    {
        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(typeof(MappingConfig).Assembly);
        service.AddSingleton(config);
        service.AddScoped<IMapper, ServiceMapper>();
        service.AddScoped<GetAllProductsQuery>();
        service.AddScoped<GetByIdProductQuery>();
        service.AddScoped<GetAllTypesQuery>();
        service.AddScoped<GetAllBrandsQuery>();
      
        return service;
    }
}
