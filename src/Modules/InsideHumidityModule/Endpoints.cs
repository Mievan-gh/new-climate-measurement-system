using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Modules.InsideHumidityModule;
using Shared.Models;

namespace Modules.InsideHumidityModule;

public static class Endpoints
{
    public static IEndpointRouteBuilder MapInsideHumidityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/measurements/inside/humidity")
            .WithTags("InsideHumidity");

        group.MapPost("/", async(MeasurementRequest request, IInsideHumidityService service) =>{
            var result = await service.GetInsideHumidityAsync(request);
            return result.StatusCode switch
            {
                MeasurementStatusCode.Created => Results.Created(string.Empty, result.Data),
                MeasurementStatusCode.Found => Results.Ok(result.Data),
                MeasurementStatusCode.BadRequest => Results.BadRequest(result.ErrorMessage),
                MeasurementStatusCode.AlreadyExists => Results.Conflict(result.ErrorMessage),
                _ => Results.Problem(detail: result.ErrorMessage, statusCode: (int)MeasurementStatusCode.InternalServerError)
            };
        });

        group.MapGet("/latest", async (IInsideHumidityService service) =>
        {
            var result = await service.GetLatestMeasurementAsync();

            return result.StatusCode switch
            {
                MeasurementStatusCode.Found => Results.Ok(result.Data),
                MeasurementStatusCode.NotFound => Results.NotFound(result.ErrorMessage),
                _ => Results.Problem(detail: result.ErrorMessage, statusCode: (int)MeasurementStatusCode.InternalServerError)
            };
        });

        

        return endpoints;
    }
}
