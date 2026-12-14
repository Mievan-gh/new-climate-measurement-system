using Shared.Models;

namespace InsideTemperatureModule;

internal class InsideTemperatureService
{
    private readonly List<Measurement> _measurements = [];

    public void SaveMeasurement(MeasurementRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.DeviceId))
            throw new ArgumentException("DeviceId is required");

        var type = request.Type?.Trim().ToLowerInvariant();
        if (type != "temperature")
            throw new ArgumentException("Type must be temperature.");

        var location = request.Location?.Trim().ToLowerInvariant();
        if (location != "inside")
            throw new ArgumentException("Location must be inside.");
        
        if (request.Unit.Trim() != "°C")
            throw new ArgumentException("Unit must be °C");

        if (request.Value < 0)
            throw new ArgumentException("Indoor temperature cannot be negative");

        var measurement = new Measurement
        {
            DeviceId = request.DeviceId.Trim(),
            Type = request.Type?.Trim(),
            Location = request.Location?.Trim(),
            Value = request.Value,
            Unit = request.Unit.Trim(),
            Timestamp = request.Timestamp
        };

        _measurements.Add(measurement);
    }

    public Measurement? GetLatestMeasurement()
    {
        var measurement = _measurements
            .OrderByDescending(m => m.Timestamp)
            .FirstOrDefault();

        return measurement;
    }
}