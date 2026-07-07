using FuelTrackerAPI.Domain;
using FuelTrackerAPI.Dtos;
using FuelTrackerAPI.Repositories;
using FuelTrackerAPI.Security;

namespace FuelTrackerAPI.Services;

public sealed class UserService(IUserRepository userRepository, IPasswordHasher passwordHasher) : IUserService
{
    public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
    {
        var users = await userRepository.GetAllAsync();

        return users.Select(ToResponse);
    }

    public async Task<UserResponseDto?> GetByIdAsync(Guid id)
    {
        var user = await userRepository.GetByIdAsync(id);

        return user is null ? null : ToResponse(user);
    }

    public async Task<Guid> CreateAsync(CreateUserDto dto)
    {
        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = passwordHasher.Hash(dto.Password),
            CpfEncrypted = dto.CpfEncrypted,
            Role = dto.Role
        };

        return await userRepository.CreateAsync(user);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateUserDto dto)
    {
        var user = await userRepository.GetByIdAsync(id);

        if (user is null)
        {
            return false;
        }

        user.Name = dto.Name;
        user.Email = dto.Email;
        user.CpfEncrypted = dto.CpfEncrypted;
        user.Role = dto.Role;

        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            user.PasswordHash = passwordHasher.Hash(dto.Password);
        }

        return await userRepository.UpdateAsync(user);
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        return userRepository.DeleteAsync(id);
    }

    private static UserResponseDto ToResponse(User user)
    {
        return new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}
