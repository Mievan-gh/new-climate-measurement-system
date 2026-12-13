using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Modules.InsideTemperatureModule;

public static class Endpoints
{
    public static IEndpointRouteBuilder MapInsideTemperatureEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/inside-temperature")
            .WithTags("InsideTemperature");

        group.MapPost("/inside/measurements", () => { return Results.Created(); });
        group.MapGet("/inside/latest", () => { return Results.Ok(); });
        group.MapGet("/inside/measurements", () => { return Results.Ok(); });

        return endpoints;
    }
}
