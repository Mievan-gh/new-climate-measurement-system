using Shared.Models;

namespace Modules.InsideHumidityModule;

public interface IInsideHumidityService
{
    Task<MeasurementResult> GetInsideHumidityAsync(MeasurementRequest request);
    Task<MeasurementResult> GetLatestMeasurementAsync();
}

public class InsideHumidityService : IInsideHumidityService
{
    private readonly object _lock = new object();
    private MeasurementResponse? _lastMeasurement;

    public Task<MeasurementResult> GetInsideHumidityAsync(MeasurementRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.DeviceId))
        {
            return Task.FromResult(new MeasurementResult
            {
                StatusCode = MeasurementStatusCode.BadRequest,
                ErrorMessage = "DeviceId is required."
            });
        }

        if (request.Value is null or < 0 or > 100m)
        {
            return Task.FromResult(new MeasurementResult
            {
                StatusCode = MeasurementStatusCode.BadRequest,
                ErrorMessage = "Value must be between 0 and 100."
            });
        }

        if (request.Unit != "%")
        {
            return Task.FromResult(new MeasurementResult
            {
                StatusCode = MeasurementStatusCode.BadRequest,
                ErrorMessage = "Unit must be \"%\"."
            });
        }

        if (request.Timestamp == default)
        {
            return Task.FromResult(new MeasurementResult
            {
                StatusCode = MeasurementStatusCode.BadRequest,
                ErrorMessage = "Timestamp is required."
            });
        }

        var response = new MeasurementResponse
        {
            Value = request.Value.Value,
            Unit = request.Unit,
            Timestamp = request.Timestamp
        };

        lock (_lock)
        {
            _lastMeasurement = response;
        }

        return Task.FromResult(new MeasurementResult
        {
            StatusCode = MeasurementStatusCode.Created,
            Data = response
        });
    }

    public Task<MeasurementResult> GetLatestMeasurementAsync()
    {
        lock (_lock)
        {
            if (_lastMeasurement is null)
            {
                return Task.FromResult(new MeasurementResult
                {
                    StatusCode = MeasurementStatusCode.NotFound,
                    ErrorMessage = "No measurement found."
                });
            }

            return Task.FromResult(new MeasurementResult
            {
                StatusCode = MeasurementStatusCode.Found,
                Data = _lastMeasurement
            });
        }
    }
}
