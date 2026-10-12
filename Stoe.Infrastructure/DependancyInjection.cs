using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Store.Domain.Reposirories;
using Store.Infrastructure.DbContexts;
using Store.Infrastructure.Interceptors;
using Store.Infrastructure.Repositories;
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
        service.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        service.AddScoped(typeof(IReadRepository<>), typeof(Repository<>));

        service.AddScoped<IUnitOfWork, UnitOfWork>();

        return service;
    }
}