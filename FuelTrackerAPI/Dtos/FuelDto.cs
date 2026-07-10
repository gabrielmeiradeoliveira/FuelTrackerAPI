using FuelTrackerAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace FuelTrackerAPI.Dtos;

public class FuelDto
{
    [Required]
    public Guid VehicleId { get; set; }

    [EnumDataType(typeof(FuelTypeEnum))]
    public FuelTypeEnum FuelType { get; set; }

    [Required, StringLength(120)]
    public string GasStation { get; set; } = string.Empty;

    [StringLength(80)]
    public string? FuelBrand { get; set; }

    [Range(typeof(decimal), "0.01", "10000000")]
    public decimal TotalAmount { get; set; }

    [Range(typeof(decimal), "0.001", "1000000")]
    public decimal Liters { get; set; }

    [Range(0, 10000000)]
    public int OdometerKm { get; set; }

    public DateTime FilledAt { get; set; }
}
