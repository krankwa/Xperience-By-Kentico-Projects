using Microsoft.Extensions.DependencyInjection;

namespace Edukate;

public static class EdukateServiceCollectionExtensions
{
    public static IServiceCollection AddEdukateServices(this IServiceCollection services)
    {
        services.AddScoped<INavigationService, NavigationService>();
        return services;
    }
}