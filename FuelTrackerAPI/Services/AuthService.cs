using FuelTrackerAPI.Domain;
using FuelTrackerAPI.Dtos;
using FuelTrackerAPI.Enums;
using FuelTrackerAPI.Repositories;
using FuelTrackerAPI.Security;

namespace FuelTrackerAPI.Services;

public sealed class AuthService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService) : IAuthService
{
    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await userRepository.GetByEmailAsync(dto.Email);

        if (user is null || !passwordHasher.Verify(dto.Password, user.PasswordHash))
        {
            return null;
        }

        return ToAuthResponse(user);
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterUserDto dto)
    {
        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = passwordHasher.Hash(dto.Password),
            CpfEncrypted = dto.CpfEncrypted,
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
