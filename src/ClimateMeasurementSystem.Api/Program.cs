using ClimateMeasurementSystem.Api.Configuration;
using Modules.OutsideTemperatureModule;
using Modules.InsideTemperatureModule;
using Modules.InsideHumidityModule;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddApiCors();

builder.Services.AddOutsideTemperatureModule();
builder.Services.AddInsideTemperatureModule();
builder.Services.AddInsideHumidityModule();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.MapApiDocumentation();
}

app.MapOutsideTemperatureEndpoints();
app.MapInsideTemperatureEndpoints();
app.MapInsideHumidityEndpoints();

app.Run();
