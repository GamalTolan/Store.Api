using Store.Api.Middlewares;
using System.Text.Json.Serialization;

namespace Store.Api;

public static class DependancyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionMiddleware>();
        services.AddControllers().AddJsonOptions(options =>
        {
           options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
        });
       
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        return services;
    }
}
