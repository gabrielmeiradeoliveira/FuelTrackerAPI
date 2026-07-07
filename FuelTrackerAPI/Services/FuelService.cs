using FuelTrackerAPI.Domain;
using FuelTrackerAPI.Dtos;
using FuelTrackerAPI.Repositories;

namespace FuelTrackerAPI.Services;

public class FuelService(IFuelRepository fuelRepository) : IFuelService
{
    public Task<IEnumerable<Fuel>> GetByVehicleIdAsync(Guid vehicleId)
    {
        return fuelRepository.GetByVehicleIdAsync(vehicleId);
    }

    public Task<Fuel?> GetByIdAsync(Guid id)
    {
        return fuelRepository.GetByIdAsync(id);
    }

    public Task<Guid> CreateAsync(FuelDto dto)
    {
        var fuel = new Fuel
        {
            VehicleId = dto.VehicleId,
            FuelType = dto.FuelType,
            GasStation = dto.GasStation,
            FuelBrand = dto.FuelBrand,
            TotalAmount = dto.TotalAmount,
            Liters = dto.Liters,
            OdometerKm = dto.OdometerKm,
            FilledAt = dto.FilledAt
        };

        return fuelRepository.CreateAsync(fuel);
    }

    public async Task<bool> UpdateByIdAsync(Guid id, UpdateFuelDto dto)
    {
        var fuel = await fuelRepository.GetByIdAsync(id);

        if (fuel is null)
            return false;

        fuel.FuelType = dto.FuelType;
        fuel.VehicleId = dto.VehicleId;
        fuel.GasStation = dto.GasStation;
        fuel.FuelBrand = dto.FuelBrand;
        fuel.TotalAmount = dto.TotalAmount;
        fuel.Liters = dto.Liters;
        fuel.OdometerKm = dto.OdometerKm;
        fuel.FilledAt = dto.FilledAt;

        return await fuelRepository.UpdateAsync(fuel);
    }

    public Task<bool> DeleteByIdAsync(Guid id)
    {
        return fuelRepository.DeleteAsync(id);
    }
}
