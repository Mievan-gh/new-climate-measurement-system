using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Modules.InsideHumidityModule;

public static class Endpoints
{
    public static IEndpointRouteBuilder MapInsideHumidityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/inside-humidity")
            .WithTags("InsideHumidity");

        group.MapGet("/", () => new { Module = "InsideHumidityModule" });

        return endpoints;
    }
}
