using Shared.Models;

namespace InsideHumidityModule;

public class MeasurementResult
{
    public MeasurementStatusCode StatusCode { get; set; }
    public MeasurementResponse? Data { get; set; }
    public string? ErrorMessage { get; set; }
}
