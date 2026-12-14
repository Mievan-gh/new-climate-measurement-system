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
        var group = endpoints.MapGroup("/api/measurements")
            .WithTags("InsideTemperature");

        group.MapPost("/inside/temperature", (MeasurementRequest request, InsideTemperatureService service) =>
        {
            try
            {
                service.SaveMeasurement(request);

                return Results.Created("/inside/temperature/latest", new
                {
                    Message = "Measurement created successfully."
                });
            }

            catch (ArgumentException ex)
            {
                return Results.BadRequest(new
                {
                    Error = ex.Message
                });
            }

            catch (Exception)
            {
                return Results.Problem("An unexpected error occurred.");
            }
        });

        group.MapGet("/inside/temperature/latest", (InsideTemperatureService service) =>
        {
            var latestMeasurement = service.GetLatestMeasurement();
            if (latestMeasurement == null)
                return Results.NotFound(new
                {
                    Error = "No inside temperature measurements found."
                });

            var response = new MeasurementResponse
            {
                Value = latestMeasurement.Value,
                Unit = latestMeasurement.Unit,
                Timestamp = latestMeasurement.Timestamp
            };
            return Results.Ok(response);
        });

        return endpoints;
    }
}