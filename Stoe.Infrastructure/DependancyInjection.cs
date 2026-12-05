using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using Store.Application.Commons.Interfaces;
using Store.Application.Commons.Options;
using Store.Application.Commons.Settings;
using Store.Domain.Reposirories;
using Store.Domain.Repositories;
using Store.Infrastructure.Caching;
using Store.Infrastructure.DbContexts;
using Store.Infrastructure.Identity;
using Store.Infrastructure.Identity.Email;
using Store.Infrastructure.Interceptors;
using Store.Infrastructure.Payments;
using Store.Infrastructure.Repositories;
using Store.Infrastructure.Seeding;
using static Org.BouncyCastle.Math.EC.ECCurve;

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
                .EnableSensitiveDataLogging()
                .AddInterceptors(serviceProvider.GetRequiredService<SoftDeleteInterceptor>());
        });
        service.AddDbContext<StoreIdentityDbContext>((serviceProvider, options) =>
        {
            options
                .UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                sql => sql.MigrationsHistoryTable("__IdentityMigrationHistory"))
                .EnableSensitiveDataLogging()
                .AddInterceptors(serviceProvider.GetRequiredService<SoftDeleteInterceptor>());
        });

        service.AddScoped<IDataSeeder, ProductBrandSeeder>();
        service.AddScoped<IDataSeeder, ProductTypeSeeder>();
        service.AddScoped<IDataSeeder, ProductSeeder>();
        service.AddScoped<IDataSeeder, IdentitySeeder>();
        service.AddScoped<IDataSeeder, DeliveryMethodSeeder>();
        service.AddHttpClient<ProductSeeder>();
        service.AddScoped<DatabaseSeeder>();
        service.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        service.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        service.AddScoped(typeof(IReadRepository<>), typeof(Repository<>));
        service.AddScoped<IUnitOfWork, UnitOfWork>();
        service.AddScoped<IIdentityService, IdentityService>();
        service.AddScoped<ICurrentUserService, CurrentUserService>();
        service.AddScoped<IRefreshTokenService, RefreshTokenService>();
        service.AddScoped<ITokenGenerator, JwtTokenGenerator>();
        service.AddScoped<IPaymentService, StripePaymentService>();
        service.Configure<StripeSettings>(configuration.GetSection("Stripe"));

        service.AddHybridCache(); 

        AddBasketCache(service, configuration);
        AddEmailServices(service, configuration);

        return service;
    }

    private static void AddBasketCache(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<CacheEntryPolicy>("Basket")
        .Bind(configuration.GetSection("CachedAggregate:Basket"))
        .ValidateOnStart();

        services.AddSingleton<IValidateOptions<CacheEntryPolicy>, CacheEntryPolicyValidator>();
        var redisConnection = configuration.GetConnectionString("Redis");
        if (!string.IsNullOrEmpty(redisConnection))
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnection;

            });
        }
        services.AddHybridCache();
        services.AddScoped(typeof(ICachedAggregateStore<>), typeof(CachedAggregateStore<>));
        services.AddScoped<IBasketStore, HybirdBasketStore>();

    }
    private static void AddEmailServices(IServiceCollection services, IConfiguration configuration)
    {
        var redisConnection = configuration.GetConnectionString("Redis");

        if (string.IsNullOrWhiteSpace(redisConnection))
            throw new InvalidOperationException(
                "Redis connection string is required for OTP storage.");
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConnection;
            options.InstanceName = "Store:";
        });

        services.AddSingleton<IConnectionMultiplexer>(
            _ => ConnectionMultiplexer.Connect(redisConnection));

        services.Configure<EmailSettings>(
            configuration.GetSection(EmailSettings.SectionName));

        services.Configure<EmailVerificationSettings>(
            configuration.GetSection(EmailVerificationSettings.SectionName));

        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddSingleton<IOtpGenerator, OtpGenerator>();

        services.AddScoped<
            IEmailVerificationCodeStore,
            HybridEmailVerificationCodeStore>();
    }
}