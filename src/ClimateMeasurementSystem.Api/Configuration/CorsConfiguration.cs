using Microsoft.Extensions.DependencyInjection;

namespace ClimateMeasurementSystem.Api.Configuration;

internal static class CorsConfiguration
{
    public static IServiceCollection AddApiCors(this IServiceCollection services)
    {
        return services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });
    }
}
