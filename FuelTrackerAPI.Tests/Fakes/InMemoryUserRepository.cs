using FuelTrackerAPI.Domain;
using FuelTrackerAPI.Repositories;

namespace FuelTrackerAPI.Tests.Fakes;

internal sealed class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> _users = [];

    public InMemoryUserRepository(IEnumerable<User>? users = null)
    {
        if (users is not null)
        {
            _users.AddRange(users);
        }
    }

    public Task<Guid> CreateAsync(User user)
    {
        user.Id = user.Id == Guid.Empty ? Guid.NewGuid() : user.Id;
        user.CreatedAt = user.CreatedAt == default ? DateTime.UtcNow : user.CreatedAt;
        _users.Add(user);

        return Task.FromResult(user.Id);
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        return Task.FromResult(_users.RemoveAll(user => user.Id == id) > 0);
    }

    public Task<IEnumerable<User>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<User>>(_users);
    }

    public Task<User?> GetByEmailAsync(string email)
    {
        return Task.FromResult(_users.FirstOrDefault(user =>
            string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)));
    }

    public Task<User?> GetByIdAsync(Guid id)
    {
        return Task.FromResult(_users.FirstOrDefault(user => user.Id == id));
    }

    public Task<bool> UpdateAsync(User user)
    {
        var index = _users.FindIndex(existingUser => existingUser.Id == user.Id);

        if (index < 0)
        {
            return Task.FromResult(false);
        }

        _users[index] = user;

        return Task.FromResult(true);
    }
}
