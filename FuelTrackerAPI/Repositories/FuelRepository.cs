using Dapper;
using FuelTrackerAPI.Data;
using FuelTrackerAPI.Domain;

namespace FuelTrackerAPI.Repositories;

public class FuelRepository(IDbConnectionFactory connectionFactory) : IFuelRepository
{
    public async Task<IEnumerable<Fuel>> GetByVehicleIdAsync(Guid vehicleId)
    {
        using var connection = connectionFactory.CreateConnection();

        const string sql = """
            SELECT *
            FROM fuel_entries
            WHERE vehicle_id = @VehicleId
            ORDER BY filled_at DESC;
            """;

        return await connection.QueryAsync<Fuel>(sql, new
        {
            VehicleId = vehicleId
        });
    }

    public async Task<Fuel?> GetByIdAsync(Guid id)
    {
        using var connection = connectionFactory.CreateConnection();

        const string sql = """
            SELECT *
            FROM fuel_entries
            WHERE id = @Id;
            """;

        return await connection.QueryFirstOrDefaultAsync<Fuel>(sql, new
        {
            Id = id
        });
    }

    public async Task<Guid> CreateAsync(Fuel fuel)
    {
        using var connection = connectionFactory.CreateConnection();

        fuel.Id = Guid.NewGuid();
        fuel.CreatedAt = DateTime.UtcNow;

        const string sql = """
            INSERT INTO fuel_entries
            (
                id,
                vehicle_id,
                fuel_type,
                gas_station,
                fuel_brand,
                total_amount,
                liters,
                odometer_km,
                filled_at,
                created_at
            )
            VALUES
            (
                @Id,
                @VehicleId,
                @FuelType,
                @GasStation,
                @FuelBrand,
                @TotalAmount,
                @Liters,
                @OdometerKm,
                @FilledAt,
                @CreatedAt
            );
            """;

        await connection.ExecuteAsync(sql, fuel);

        return fuel.Id;
    }

    public async Task<bool> UpdateAsync(Fuel fuel)
    {
        using var connection = connectionFactory.CreateConnection();

        fuel.UpdatedAt = DateTime.UtcNow;

        const string sql = """
            UPDATE fuel_entries
            SET
                vehicle_id = @VehicleId,
                fuel_type = @FuelType,
                gas_station = @GasStation,
                fuel_brand = @FuelBrand,
                total_amount = @TotalAmount,
                liters = @Liters,
                odometer_km = @OdometerKm,
                filled_at = @FilledAt,
                updated_at = @UpdatedAt
            WHERE id = @Id;
            """;

        return await connection.ExecuteAsync(sql, fuel) > 0;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        using var connection = connectionFactory.CreateConnection();

        const string sql = """
            DELETE
            FROM fuel_entries
            WHERE id = @Id;
            """;

        return await connection.ExecuteAsync(sql, new
        {
            Id = id
        }) > 0;
    }
}
