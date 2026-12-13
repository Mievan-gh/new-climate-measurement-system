using InsideTemperatureModule;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Models;

namespace Modules.InsideTemperatureModule;

public static class Endpoints
{
    public static IEndpointRouteBuilder MapInsideTemperatureEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/inside-temperature")
            .WithTags("InsideTemperature");

        group.MapPost("/inside/measuremnets", (MeasurementRequest request, InsideTemperatureService service) =>
        {
            service.SaveMeasurement(request);
            return Results.Created();
        });
        

        return endpoints;
    }
}
