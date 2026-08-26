using Microsoft.Extensions.DependencyInjection;

namespace HomePro;

public static class HomeProServiceCollectionExtensions
{
    public static IServiceCollection AddHomeProServices(this IServiceCollection services)
    {
        services.AddScoped<INavigationService, NavigationService>();
        return services;
    }
}