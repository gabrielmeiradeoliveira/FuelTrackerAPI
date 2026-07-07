using FuelTrackerAPI.Dtos;

namespace FuelTrackerAPI.Services;

public interface IVehicleService
{
    Task<Guid> CreateAsync(VehicleDto dto);
    Task<bool> DeleteAsync(Guid id);
    Task<VehicleResponseDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<VehicleResponseDto>> GetByUserIdAsync(Guid userId);
    Task<bool> UpdateAsync(Guid id, UpdateVehicleDto dto);
}
