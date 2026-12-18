using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Models;

namespace Modules.OutsideTemperatureModule;

public static class Endpoints
{
    public static IEndpointRouteBuilder MapOutsideTemperatureEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/api/measurements/outside/temperature")
            .WithTags("OutsideTemperature");

        group.MapPost("/", async Task<IResult> (
            MeasurementRequest request,
            IOutsideTemperatureService service) =>
        {
            var result = await service.AddMeasurementAsync(request);

            return result switch
            {
                MeasurementStatusCode.Created => Results.StatusCode(201),
                MeasurementStatusCode.BadRequest => Results.BadRequest("Invalid measurement"),
                _ => Results.StatusCode(500)
            };
        });

        group.MapGet("/latest", async Task<IResult> (
            IOutsideTemperatureService service) =>
        {
            var result = await service.GetLatestMeasurementAsync();

            if (result == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(result);
        });

        return endpoints;
    }
}