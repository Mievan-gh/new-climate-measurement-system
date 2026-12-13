using Shared.Models;

namespace Modules.OutsideTemperatureModule;

public class OutsideTemperatureService : IOutsideTemperatureService
{
    private readonly IOutsideTemperatureRepository _repository;

    public OutsideTemperatureService(
        IOutsideTemperatureRepository repository)
    {
        _repository = repository;
    }

    public async Task<MeasurementStatusCode> AddMeasurementAsync(
        MeasurementRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.DeviceId) ||
            request.Value == null ||
            string.IsNullOrWhiteSpace(request.Unit) ||
            request.Timestamp == default)
        {
            return MeasurementStatusCode.BadRequest;
        }

        var measurement = new Measurement
        {
            DeviceId = request.DeviceId,
            Type = request.Type,
            Location = request.Location,
            Value = request.Value.Value,
            Unit = request.Unit,
            Timestamp = request.Timestamp
        };

        await _repository.AddMeasurementAsync(measurement);

        return MeasurementStatusCode.Created;
    }

    public async Task<MeasurementResponse?> GetLatestMeasurementAsync()
    {
        var measurement = await _repository.GetLatestMeasurementAsync();

        if (measurement == null)
        {
            return null;
        }

        return new MeasurementResponse
        {
            Value = measurement.Value,
            Unit = measurement.Unit,
            Timestamp = measurement.Timestamp
        };
    }
}