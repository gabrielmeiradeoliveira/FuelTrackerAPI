using System.ComponentModel.DataAnnotations;

namespace FuelTrackerAPI.Dtos;

public class VehicleDto
{
    [Required]
    public Guid UserId { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [StringLength(80)]
    public string? Brand { get; set; }

    [StringLength(80)]
    public string? Model { get; set; }

    [Range(1900, 9999)]
    public short? Year { get; set; }

    [StringLength(10)]
    public string? Plate { get; set; }

    [RegularExpression("^\\d{11}$", ErrorMessage = "Renavam must contain 11 digits.")]
    public string? Renavam { get; set; }
}

public sealed class UpdateVehicleDto : VehicleDto
{
}

public sealed class VehicleResponseDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public short? Year { get; set; }
    public string? Plate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
