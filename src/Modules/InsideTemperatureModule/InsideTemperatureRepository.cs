using Shared.Models;

namespace InsideTemperatureModule
{
    public class InsideTemperatureRepository : IInsideTemperatureRepository
    {
        private readonly List<Measurement> _measurements = [];

        public void Save(Measurement measurement)
        {
            _measurements.Add(measurement);
        }

        public Measurement? GetLatest()
        {
            return _measurements
                .OrderByDescending(m => m.Timestamp)
                .FirstOrDefault();
        }
    }
}
