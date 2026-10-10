using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using Store.Application.Brands.Dtos;
using Store.Application.Brands.Queries;
using Store.Application.Brands.Queries.Handlers;
using Store.Application.Messaging;
using Store.Application.Products;
using Store.Application.Products.Dtos;
using Store.Application.Products.Quries;
using Store.Application.Products.Quries.Handlers;
using Store.Application.Types.Dtos;
using Store.Application.Types.Quries;
using Store.Application.Types.Quries.Handlers;
using Store.Domain.Common;
using System.Reflection;

namespace Store.Application;

public static class DependancyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection service)
    {
        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(typeof(MappingConfig).Assembly);
        service.AddSingleton(config);
        service.AddScoped<IMapper, ServiceMapper>();
        service.AddScoped<ISender, Sender>();
        service.AddScoped<IQueryHandler<GetByIdProductQuery, Result<GetByIdProductResponce>>, GetByIdProductQueryHandler>();
        service.AddScoped<IQueryHandler<GetAllProductsQuery, Result<IReadOnlyList<GetAllProductsResponce>>>, GetAllProductsQueryHandler>();
        service.AddScoped<IQueryHandler<GetAllTypesQuery, Result<IReadOnlyList<GetAllTypesResponce>>>, GetAllTypesQueryHandler>();
        service.AddScoped<IQueryHandler<GetAllBrandsQuery, Result<IReadOnlyList<GetAllBrandsResponce>>>,GetAllBrandsQueryHandler>();

        return service;
    }

  
}
