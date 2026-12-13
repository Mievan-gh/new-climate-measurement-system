using Shared.Models;

namespace Modules.OutsideTemperatureModule;

public class OutsideTemperatureRepository : IOutsideTemperatureRepository
{
    private readonly List<Measurement> _measurements = new();

    public Task AddMeasurementAsync(Measurement measurement)
    {
        lock (_measurements)
        {
            _measurements.Add(measurement);
        }

        return Task.CompletedTask;
    }

    public Task<Measurement?> GetLatestMeasurementAsync()
    {
        lock (_measurements)
        {
            var latest = _measurements
                .OrderByDescending(m => m.Timestamp)
                .FirstOrDefault();

            return Task.FromResult(latest);
        }
    }
}