using FuelTrackerAPI.Dtos;

namespace FuelTrackerAPI.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    Task<AuthResponseDto> RegisterAsync(RegisterUserDto dto);
}
