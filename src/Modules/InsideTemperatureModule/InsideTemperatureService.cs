using Shared.Models;

namespace InsideTemperatureModule;

internal class InsideTemperatureService
{
    private readonly List<Measurement> _measurements = [];

    public void SaveMeasurement(MeasurementRequest request)
    {
        var measurement = new Measurement(
            request.DeviceId.Trim(),
            request.Type?.Trim(),
            request.Location?.Trim(),
            request.Value,
            request.Unit.Trim(),
            request.Timestamp
        );

        _measurements.Add(measurement);
    }

    public Measurement? GetLatestMeasurement()
    {
        var measurement = _measurements.OrderByDescending(m => m.Timestamp).FirstOrDefault();

        return measurement;
    }
}