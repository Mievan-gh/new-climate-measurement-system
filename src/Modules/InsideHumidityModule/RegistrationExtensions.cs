using InsideHumidityModule;
using Microsoft.Extensions.DependencyInjection;

namespace InsideHumidityModule;

public static class RegistrationExtensions
{
    public static IServiceCollection AddInsideHumidityModule(this IServiceCollection services)
    {
        services.AddSingleton<IInsideHumidityService, InsideHumidityService>();

        return services;
    }
}
