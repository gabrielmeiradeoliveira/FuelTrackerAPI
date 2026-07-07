using FuelTrackerAPI.Enums;

namespace FuelTrackerAPI.Domain;

public class User
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string? CpfEncrypted { get; set; }

    public UserRoleEnum Role { get; set; } = UserRoleEnum.User;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
