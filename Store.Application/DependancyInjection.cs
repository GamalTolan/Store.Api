using Microsoft.Extensions.DependencyInjection;

namespace Store.Application;

public static class DependancyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection service)
    {
        return service;
    }
}
