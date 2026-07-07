using FuelTrackerAPI.Enums;

namespace FuelTrackerAPI.Domain;

public class Fuel
{
    public Guid Id { get; set; }

    public Guid VehicleId { get; set; }

    public FuelTypeEnum FuelType { get; set; }

    public string GasStation { get; set; } = string.Empty;

    public string? FuelBrand { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal Liters { get; set; }

    public decimal PricePerLiter => Liters > 0 ? TotalAmount / Liters : 0;

    public int OdometerKm { get; set; }

    public DateTime FilledAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
