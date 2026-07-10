using FuelTrackerAPI.Domain;
using FuelTrackerAPI.Dtos;
using FuelTrackerAPI.Repositories;
using FuelTrackerAPI.Security;

namespace FuelTrackerAPI.Services;

public sealed class UserService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IEncryptionService encryptionService) : IUserService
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
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim(),
            PasswordHash = passwordHasher.Hash(dto.Password),
            CpfEncrypted = string.IsNullOrWhiteSpace(dto.Cpf) ? null : encryptionService.Encrypt(dto.Cpf),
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

        user.Name = dto.Name.Trim();
        user.Email = dto.Email.Trim();
        user.CpfEncrypted = string.IsNullOrWhiteSpace(dto.Cpf) ? null : encryptionService.Encrypt(dto.Cpf);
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
