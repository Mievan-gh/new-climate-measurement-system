using ClimateMeasurementSystem.Api.Configuration;
using Modules.InsideHumidityModule;
using Modules.InsideTemperatureModule;
using Modules.OutsideTemperatureModule;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddApiCors();

builder.Services.AddOutsideTemperatureModule();
builder.Services.AddInsideTemperatureModule();
builder.Services.AddInsideHumidityModule();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.MapApiDocumentation();
}

app.MapOutsideTemperatureEndpoints();
app.MapInsideTemperatureEndpoints();
app.MapInsideHumidityEndpoints();

app.Run();