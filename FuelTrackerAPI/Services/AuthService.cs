using FuelTrackerAPI.Domain;
using FuelTrackerAPI.Dtos;
using FuelTrackerAPI.Enums;
using FuelTrackerAPI.Repositories;
using FuelTrackerAPI.Security;

namespace FuelTrackerAPI.Services;

public sealed class AuthService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IEncryptionService encryptionService,
    IJwtTokenService jwtTokenService) : IAuthService
{
    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await userRepository.GetByEmailAsync(dto.Email.Trim());

        if (user is null || !passwordHasher.Verify(dto.Password, user.PasswordHash))
        {
            return null;
        }

        return ToAuthResponse(user);
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterUserDto dto)
    {
        var email = dto.Email.Trim();

        if (await userRepository.GetByEmailAsync(email) is not null)
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }

        var user = new User
        {
            Name = dto.Name.Trim(),
            Email = email,
            PasswordHash = passwordHasher.Hash(dto.Password),
            CpfEncrypted = string.IsNullOrWhiteSpace(dto.Cpf) ? null : encryptionService.Encrypt(dto.Cpf),
            Role = UserRoleEnum.User
        };

        user.Id = await userRepository.CreateAsync(user);

        return ToAuthResponse(user);
    }

    private AuthResponseDto ToAuthResponse(User user)
    {
        return new AuthResponseDto
        {
            Token = jwtTokenService.GenerateToken(user),
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role
        };
    }
}
