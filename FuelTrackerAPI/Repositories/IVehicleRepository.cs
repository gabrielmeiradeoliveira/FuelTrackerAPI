using FuelTrackerAPI.Domain;

namespace FuelTrackerAPI.Repositories
{
    public interface IVehicleRepository
    {
        Task<Guid> CreateAsync(Vehicle vehicle);
        Task<bool> DeleteAsync(Guid id);
        Task<Vehicle?> GetByIdAsync(Guid id);
        Task<IEnumerable<Vehicle>> GetByUserIdAsync(Guid userId);
        Task<bool> UpdateAsync(Vehicle vehicle);
    }
}