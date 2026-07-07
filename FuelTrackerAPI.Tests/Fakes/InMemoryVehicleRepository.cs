using FuelTrackerAPI.Domain;
using FuelTrackerAPI.Repositories;

namespace FuelTrackerAPI.Tests.Fakes;

internal sealed class InMemoryVehicleRepository : IVehicleRepository
{
    private readonly List<Vehicle> _vehicles = [];

    public Vehicle? LastCreated { get; private set; }

    public Task<Guid> CreateAsync(Vehicle vehicle)
    {
        vehicle.Id = vehicle.Id == Guid.Empty ? Guid.NewGuid() : vehicle.Id;
        vehicle.CreatedAt = vehicle.CreatedAt == default ? DateTime.UtcNow : vehicle.CreatedAt;
        LastCreated = vehicle;
        _vehicles.Add(vehicle);

        return Task.FromResult(vehicle.Id);
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        return Task.FromResult(_vehicles.RemoveAll(vehicle => vehicle.Id == id) > 0);
    }

    public Task<Vehicle?> GetByIdAsync(Guid id)
    {
        return Task.FromResult(_vehicles.FirstOrDefault(vehicle => vehicle.Id == id));
    }

    public Task<IEnumerable<Vehicle>> GetByUserIdAsync(Guid userId)
    {
        return Task.FromResult<IEnumerable<Vehicle>>(_vehicles.Where(vehicle => vehicle.UserId == userId));
    }

    public Task<bool> UpdateAsync(Vehicle vehicle)
    {
        var index = _vehicles.FindIndex(existingVehicle => existingVehicle.Id == vehicle.Id);

        if (index < 0)
        {
            return Task.FromResult(false);
        }

        _vehicles[index] = vehicle;

        return Task.FromResult(true);
    }
}
