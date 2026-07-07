using FuelTrackerAPI.Enums;

namespace FuelTrackerAPI.Dtos;

public sealed class CreateUserDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? CpfEncrypted { get; set; }
    public UserRoleEnum Role { get; set; } = UserRoleEnum.User;
}

public sealed class UpdateUserDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Password { get; set; }
    public string? CpfEncrypted { get; set; }
    public UserRoleEnum Role { get; set; } = UserRoleEnum.User;
}

public sealed class UserResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRoleEnum Role { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
