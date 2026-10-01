using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Store.Application.Brands;
using Store.Application.Products;
using Store.Application.Types;
using Store.Infrastructure.DbContexts;
using Store.Infrastructure.Interceptors;
using Store.Infrastructure.Queries;
using Store.Infrastructure.Seeding;

namespace Store.Infrastructure;

public static class DependancyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection service, IConfiguration configuration)
    {
        service.AddSingleton<SoftDeleteInterceptor>();
        service.AddDbContext<StoreDbContext>((serviceProvider, options) =>
        {
            options
                .UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                .AddInterceptors(serviceProvider.GetRequiredService<SoftDeleteInterceptor>());
        });

        service.AddScoped<IDataSeeder, BroductBrandSeeder>();
        service.AddScoped<IDataSeeder, ProductTypeSeeder>();
        service.AddHttpClient<ProductSeeder>();
        service.AddScoped<IDataSeeder, ProductSeeder>();
        service.AddScoped<DatabaseSeeder>();
        service.AddScoped<IProductQueryService, ProductQueryService>();
        service.AddScoped<ITypeQueryService, TypeQueryService>();
        service.AddScoped<IBrandQueryService, BrandQueryService>();
       

        return service;
    }
}