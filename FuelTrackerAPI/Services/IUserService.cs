using FuelTrackerAPI.Domain;
using FuelTrackerAPI.Dtos;

namespace FuelTrackerAPI.Services;

public interface IUserService
{
    Task<Guid> CreateAsync(CreateUserDto dto);
    Task<bool> DeleteAsync(Guid id);
    Task<IEnumerable<UserResponseDto>> GetAllAsync();
    Task<UserResponseDto?> GetByIdAsync(Guid id);
    Task<bool> UpdateAsync(Guid id, UpdateUserDto dto);
}
