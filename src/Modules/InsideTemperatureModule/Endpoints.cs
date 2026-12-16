using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Modules.InsideTemperatureModule;

public static class Endpoints
{
    public static IEndpointRouteBuilder MapInsideTemperatureEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/measurements/inside/temperature")
            .WithTags("InsideTemperature");

        group.MapGet("/", () => new { Module = "InsideTemperatureModule" });

        return endpoints;
    }
}
