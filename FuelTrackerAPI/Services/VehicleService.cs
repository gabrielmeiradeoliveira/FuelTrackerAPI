using FuelTrackerAPI.Domain;
using FuelTrackerAPI.Dtos;
using FuelTrackerAPI.Repositories;
using FuelTrackerAPI.Security;

namespace FuelTrackerAPI.Services;

public sealed class VehicleService(
    IVehicleRepository vehicleRepository,
    IEncryptionService encryptionService) : IVehicleService
{
    public async Task<IEnumerable<VehicleResponseDto>> GetByUserIdAsync(Guid userId)
    {
        var vehicles = await vehicleRepository.GetByUserIdAsync(userId);

        return vehicles.Select(ToResponse);
    }

    public async Task<VehicleResponseDto?> GetByIdAsync(Guid id)
    {
        var vehicle = await vehicleRepository.GetByIdAsync(id);

        return vehicle is null ? null : ToResponse(vehicle);
    }

    public Task<Guid> CreateAsync(VehicleDto dto)
    {
        var vehicle = new Vehicle
        {
            UserId = dto.UserId,
            Name = dto.Name,
            Brand = dto.Brand,
            Model = dto.Model,
            Year = dto.Year,
            Plate = dto.Plate,
            RenavamEncrypted = string.IsNullOrWhiteSpace(dto.Renavam) ? null : encryptionService.Encrypt(dto.Renavam)
        };

        return vehicleRepository.CreateAsync(vehicle);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateVehicleDto dto)
    {
        var vehicle = await vehicleRepository.GetByIdAsync(id);

        if (vehicle is null)
        {
            return false;
        }

        vehicle.UserId = dto.UserId;
        vehicle.Name = dto.Name;
        vehicle.Brand = dto.Brand;
        vehicle.Model = dto.Model;
        vehicle.Year = dto.Year;
        vehicle.Plate = dto.Plate;

        if (!string.IsNullOrWhiteSpace(dto.Renavam))
        {
            vehicle.RenavamEncrypted = encryptionService.Encrypt(dto.Renavam);
        }

        return await vehicleRepository.UpdateAsync(vehicle);
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        return vehicleRepository.DeleteAsync(id);
    }

    private static VehicleResponseDto ToResponse(Vehicle vehicle)
    {
        return new VehicleResponseDto
        {
            Id = vehicle.Id,
            UserId = vehicle.UserId,
            Name = vehicle.Name,
            Brand = vehicle.Brand,
            Model = vehicle.Model,
            Year = vehicle.Year,
            Plate = vehicle.Plate,
            CreatedAt = vehicle.CreatedAt,
            UpdatedAt = vehicle.UpdatedAt
        };
    }
}
