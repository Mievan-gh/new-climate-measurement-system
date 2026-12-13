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

        group.MapPost("/inside/measurements", (MeasurementRequest request, InsideTemperatureService service) =>
        {
            service.SaveMeasurement(request);
            return Results.Created();
        });

        group.MapGet("/inside/measurements/latest", (InsideTemperatureService service) =>
        {
            var latestMeasurement = service.GetLatestMeasurement();
            if (latestMeasurement == null)
                return Results.NotFound();

            return Results.Ok(latestMeasurement);
        });

        return endpoints;
    }
}
