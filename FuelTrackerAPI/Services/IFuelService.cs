using FuelTrackerAPI.Domain;
using FuelTrackerAPI.Dtos;

namespace FuelTrackerAPI.Services
{
    public interface IFuelService
    {
        Task<Guid> CreateAsync(FuelDto dto);
        Task<bool> DeleteByIdAsync(Guid id);
        Task<Fuel?> GetByIdAsync(Guid id);
        Task<IEnumerable<Fuel>> GetByVehicleIdAsync(Guid vehicleId);
        Task<bool> UpdateByIdAsync(Guid id, UpdateFuelDto dto);
    }
}