using FuelTrackerAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace FuelTrackerAPI.Dtos;

public sealed class CreateUserDto
{
    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(180)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 12)]
    public string Password { get; set; } = string.Empty;

    [RegularExpression("^\\d{11}$", ErrorMessage = "CPF must contain 11 digits.")]
    public string? Cpf { get; set; }

    [EnumDataType(typeof(UserRoleEnum))]
    public UserRoleEnum Role { get; set; } = UserRoleEnum.User;
}

public sealed class UpdateUserDto
{
    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(180)]
    public string Email { get; set; } = string.Empty;

    [StringLength(128, MinimumLength = 12)]
    public string? Password { get; set; }

    [RegularExpression("^\\d{11}$", ErrorMessage = "CPF must contain 11 digits.")]
    public string? Cpf { get; set; }

    [EnumDataType(typeof(UserRoleEnum))]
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
