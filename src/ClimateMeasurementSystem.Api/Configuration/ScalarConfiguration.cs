using Microsoft.AspNetCore.Builder;
using Scalar.AspNetCore;

namespace ClimateMeasurementSystem.Api.Configuration;

internal static class ScalarConfiguration
{
    public static void MapApiDocumentation(this WebApplication app)
    {
        app.MapOpenApi();

        app.MapScalarApiReference(options =>
        {
            options.WithDefaultHttpClient(
                ScalarTarget.CSharp,
                ScalarClient.HttpClient);

            options.WithFeaturedClients(
                new(ScalarTarget.CSharp, ScalarClient.HttpClient),
                new(ScalarTarget.JavaScript, ScalarClient.Fetch),
                new(ScalarTarget.Node, ScalarClient.Fetch),
                new(ScalarTarget.Python, ScalarClient.Requests));
        });
    }
}
