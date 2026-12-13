using Microsoft.Extensions.DependencyInjection;

namespace Modules.OutsideTemperatureModule;

public static class RegistrationExtensions
{
    public static IServiceCollection AddOutsideTemperatureModule(
        this IServiceCollection services)
    {
        services.AddSingleton<IOutsideTemperatureRepository,
            OutsideTemperatureRepository>();

        services.AddScoped<IOutsideTemperatureService,
            OutsideTemperatureService>();

        return services;
    }
}
