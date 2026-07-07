using FuelTrackerAPI.Domain;

namespace FuelTrackerAPI.Repositories
{
    public interface IFuelRepository
    {
        Task<Guid> CreateAsync(Fuel fuel);
        Task<bool> DeleteAsync(Guid id);
        Task<Fuel?> GetByIdAsync(Guid id);
        Task<IEnumerable<Fuel>> GetByVehicleIdAsync(Guid vehicleId);
        Task<bool> UpdateAsync(Fuel fuel);
    }
}