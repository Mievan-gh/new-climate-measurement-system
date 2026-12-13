using InsideTemperatureModule;
using Microsoft.Extensions.DependencyInjection;

namespace Modules.InsideTemperatureModule;

public static class RegistrationExtensions
{
    public static IServiceCollection AddInsideTemperatureModule(this IServiceCollection services)
    {
        // Register this module's services and repositories here.

        return services;
    }
}
