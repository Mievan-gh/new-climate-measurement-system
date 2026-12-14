using InsideTemperatureModule;
using Microsoft.Extensions.DependencyInjection;

namespace Modules.InsideTemperatureModule;

public static class RegistrationExtensions
{
    public static IServiceCollection AddInsideTemperatureModule(this IServiceCollection services)
    {
        services.AddSingleton<IInsideTemperatureRepository, InsideTemperatureRepository>();
        services.AddSingleton<InsideTemperatureService>();

        return services;
    }
}
