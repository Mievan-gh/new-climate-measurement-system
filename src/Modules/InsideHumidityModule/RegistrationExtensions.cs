using Modules.InsideHumidityModule;
using Microsoft.Extensions.DependencyInjection;

namespace Modules.InsideHumidityModule;

public static class RegistrationExtensions
{
    public static IServiceCollection AddInsideHumidityModule(this IServiceCollection services)
    {
        services.AddSingleton<IInsideHumidityService, InsideHumidityService>();

        return services;
    }
}
