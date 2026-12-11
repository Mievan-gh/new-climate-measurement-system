using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Modules.OutsideTemperatureModule;

public static class Endpoints
{
    public static IEndpointRouteBuilder MapOutsideTemperatureEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/outside-temperature")
            .WithTags("OutsideTemperature");

        group.MapGet("/", () => new { Module = "OutsideTemperatureModule" });

        return endpoints;
    }
}
