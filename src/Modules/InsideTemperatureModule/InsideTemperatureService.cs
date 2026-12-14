using Shared.Models;

namespace InsideTemperatureModule;

internal class InsideTemperatureService
{
    private readonly List<Measurement> _measurements = [];

    public void SaveMeasurement(MeasurementRequest request)
    {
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
        var measurement = _measurements.OrderByDescending(m => m.Timestamp).FirstOrDefault();

        return measurement;
    }

    public IReadOnlyList<Measurement> GetLatest48HoursMeasurements()
    {
        var now = DateTimeOffset.UtcNow;
        var from = now.AddHours(-48);

        var measurements = _measurements
            .Where(m => m.Timestamp >= from && m.Timestamp <= now)
            .GroupBy(m => (now - m.Timestamp).Ticks / TimeSpan.TicksPerHour)
            .Select(group => group.MaxBy(m => m.Timestamp)!)
            .OrderBy(m => m.Timestamp)
            .ToList();
        
        return measurements;
    }
}