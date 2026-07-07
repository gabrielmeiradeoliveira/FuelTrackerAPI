using Dapper;
using FuelTrackerAPI.Data;
using FuelTrackerAPI.Domain;

namespace FuelTrackerAPI.Repositories;

public class UserRepository(IDbConnectionFactory connectionFactory) : IUserRepository
{
    public async Task<IEnumerable<User>> GetAllAsync()
    {
        using var connection = connectionFactory.CreateConnection();

        const string sql = "SELECT * FROM users ORDER BY name;";

        return await connection.QueryAsync<User>(sql);
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        using var connection = connectionFactory.CreateConnection();

        const string sql = "SELECT * FROM users WHERE id = @Id;";

        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        using var connection = connectionFactory.CreateConnection();

        const string sql = "SELECT * FROM users WHERE email = @Email;";

        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
    }

    public async Task<Guid> CreateAsync(User user)
    {
        using var connection = connectionFactory.CreateConnection();

        user.Id = Guid.NewGuid();
        user.CreatedAt = DateTime.UtcNow;

        const string sql = """
            INSERT INTO users
            (
                id,
                name,
                email,
                password_hash,
                cpf_encrypted,
                role,
                created_at
            )
            VALUES
            (
                @Id,
                @Name,
                @Email,
                @PasswordHash,
                @CpfEncrypted,
                @Role,
                @CreatedAt
            );
            """;

        await connection.ExecuteAsync(sql, user);

        return user.Id;
    }

    public async Task<bool> UpdateAsync(User user)
    {
        using var connection = connectionFactory.CreateConnection();

        user.UpdatedAt = DateTime.UtcNow;

        const string sql = """
            UPDATE users
            SET
                name = @Name,
                email = @Email,
                password_hash = @PasswordHash,
                cpf_encrypted = @CpfEncrypted,
                role = @Role,
                updated_at = @UpdatedAt
            WHERE id = @Id;
            """;

        return await connection.ExecuteAsync(sql, user) > 0;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        using var connection = connectionFactory.CreateConnection();

        const string sql = "DELETE FROM users WHERE id = @Id;";

        return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
    }
}
