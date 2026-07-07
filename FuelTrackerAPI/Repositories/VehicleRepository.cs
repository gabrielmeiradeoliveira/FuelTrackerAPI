using Dapper;
using FuelTrackerAPI.Data;
using FuelTrackerAPI.Domain;

namespace FuelTrackerAPI.Repositories;

public class VehicleRepository(IDbConnectionFactory connectionFactory) : IVehicleRepository
{
    public async Task<IEnumerable<Vehicle>> GetByUserIdAsync(Guid userId)
    {
        using var connection = connectionFactory.CreateConnection();

        const string sql = """
            SELECT *
            FROM vehicles
            WHERE user_id = @UserId
            ORDER BY name;
            """;

        return await connection.QueryAsync<Vehicle>(sql, new { UserId = userId });
    }

    public async Task<Vehicle?> GetByIdAsync(Guid id)
    {
        using var connection = connectionFactory.CreateConnection();

        const string sql = """
            SELECT *
            FROM vehicles
            WHERE id = @Id;
            """;

        return await connection.QueryFirstOrDefaultAsync<Vehicle>(sql, new { Id = id });
    }

    public async Task<Guid> CreateAsync(Vehicle vehicle)
    {
        using var connection = connectionFactory.CreateConnection();

        vehicle.Id = Guid.NewGuid();
        vehicle.CreatedAt = DateTime.UtcNow;

        const string sql = """
            INSERT INTO vehicles
            (
                id,
                user_id,
                name,
                brand,
                model,
                year,
                plate,
                renavam_encrypted,
                created_at
            )
            VALUES
            (
                @Id,
                @UserId,
                @Name,
                @Brand,
                @Model,
                @Year,
                @Plate,
                @RenavamEncrypted,
                @CreatedAt
            );
            """;

        await connection.ExecuteAsync(sql, vehicle);

        return vehicle.Id;
    }

    public async Task<bool> UpdateAsync(Vehicle vehicle)
    {
        using var connection = connectionFactory.CreateConnection();

        vehicle.UpdatedAt = DateTime.UtcNow;

        const string sql = """
            UPDATE vehicles
            SET
                user_id = @UserId,
                name = @Name,
                brand = @Brand,
                model = @Model,
                year = @Year,
                plate = @Plate,
                renavam_encrypted = @RenavamEncrypted,
                updated_at = @UpdatedAt
            WHERE id = @Id;
            """;

        return await connection.ExecuteAsync(sql, vehicle) > 0;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        using var connection = connectionFactory.CreateConnection();

        const string sql = """
            DELETE
            FROM vehicles
            WHERE id = @Id;
            """;

        return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
    }
}
