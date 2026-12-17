using Shared.Models;

namespace InsideTemperatureModule
{
    public interface IInsideTemperatureRepository
    {
        void Save(Measurement measurement);

        Measurement? GetLatest();
    }
}
