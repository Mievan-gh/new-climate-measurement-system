namespace Shared.Models;

public class MeasurementResponse
{
    public decimal? Value { get; set; }

    public required string Unit { get; set; }

    public required DateTimeOffset Timestamp { get; set; }
}