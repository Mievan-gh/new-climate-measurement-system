using Microsoft.Extensions.DependencyInjection;

namespace Modules.OutsideTemperatureModule;

public static class RegistrationExtensions
{
    public static IServiceCollection AddOutsideTemperatureModule(this IServiceCollection services)
    {
        // Register this module's services and repositories here.

        return services;
    }
}
