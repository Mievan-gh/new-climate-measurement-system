using Microsoft.Extensions.DependencyInjection;

namespace Modules.InsideHumidityModule;

public static class RegistrationExtensions
{
    public static IServiceCollection AddInsideHumidityModule(this IServiceCollection services)
    {
        // Register this module's services and repositories here.

        return services;
    }
}
