using Shared.Models;

namespace Modules.OutsideTemperatureModule;

public interface IOutsideTemperatureRepository
{
    Task AddMeasurementAsync(Measurement measurement);

    Task<Measurement?> GetLatestMeasurementAsync();
}