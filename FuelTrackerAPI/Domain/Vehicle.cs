namespace FuelTrackerAPI.Domain;

public class Vehicle
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Brand { get; set; }

    public string? Model { get; set; }

    public short? Year { get; set; }

    public string? Plate { get; set; }

    public string? RenavamEncrypted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
