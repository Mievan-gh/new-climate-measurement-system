using Shared.Models;

namespace Modules.OutsideTemperatureModule;

public interface IOutsideTemperatureService
{
    Task<MeasurementStatusCode> AddMeasurementAsync(
        MeasurementRequest request);

    Task<MeasurementResponse?> GetLatestMeasurementAsync();
}