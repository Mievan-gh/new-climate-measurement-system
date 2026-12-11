using System.ComponentModel.DataAnnotations;

namespace Shared.Models;

public class MeasurementRequest
{
    [Required(ErrorMessage = "DeviceId is required")]
    public string DeviceId { get; set; } = string.Empty;
    public string? Type { get; set; }
    public string? Location { get; set; }

    [Required(ErrorMessage = "Value is required")]
    public decimal? Value { get; set; }

    [Required(ErrorMessage = "Unit is required")]
    public string Unit { get; set; } = string.Empty;

    [Required(ErrorMessage = "Timestamp is required")]
    public required DateTimeOffset Timestamp { get; set; }
}