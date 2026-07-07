using FuelTrackerAPI.Domain;

namespace FuelTrackerAPI.Repositories
{
    public interface IUserRepository
    {
        Task<Guid> CreateAsync(User user);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(Guid id);
        Task<bool> UpdateAsync(User user);
    }
}