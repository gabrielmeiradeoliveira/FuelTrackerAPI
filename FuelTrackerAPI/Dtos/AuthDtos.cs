using FuelTrackerAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace FuelTrackerAPI.Dtos;

public sealed class RegisterUserDto
{
    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(180)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 12)]
    public string Password { get; set; } = string.Empty;

    [RegularExpression("^\\d{11}$", ErrorMessage = "CPF must contain 11 digits.")]
    public string? Cpf { get; set; }
}

public sealed class LoginDto
{
    [Required, EmailAddress, StringLength(180)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 1)]
    public string Password { get; set; } = string.Empty;
}

public sealed class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRoleEnum Role { get; set; }
}
