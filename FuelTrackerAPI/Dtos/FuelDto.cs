using FuelTrackerAPI.Enums;

namespace FuelTrackerAPI.Dtos;

public class FuelDto
{
    public Guid VehicleId { get; set; }

    public FuelTypeEnum FuelType { get; set; }

    public string GasStation { get; set; } = string.Empty;

    public string? FuelBrand { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal Liters { get; set; }

    public int OdometerKm { get; set; }

    public DateTime FilledAt { get; set; }
}
