using FuelTrackerAPI.Domain;
using FuelTrackerAPI.Repositories;

namespace FuelTrackerAPI.Tests.Fakes;

internal sealed class InMemoryFuelRepository : IFuelRepository
{
    private readonly List<Fuel> _fuels = [];

    public Task<Guid> CreateAsync(Fuel fuel)
    {
        fuel.Id = fuel.Id == Guid.Empty ? Guid.NewGuid() : fuel.Id;
        fuel.CreatedAt = fuel.CreatedAt == default ? DateTime.UtcNow : fuel.CreatedAt;
        _fuels.Add(fuel);

        return Task.FromResult(fuel.Id);
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        return Task.FromResult(_fuels.RemoveAll(fuel => fuel.Id == id) > 0);
    }

    public Task<Fuel?> GetByIdAsync(Guid id)
    {
        return Task.FromResult(_fuels.FirstOrDefault(fuel => fuel.Id == id));
    }

    public Task<IEnumerable<Fuel>> GetByVehicleIdAsync(Guid vehicleId)
    {
        return Task.FromResult<IEnumerable<Fuel>>(_fuels.Where(fuel => fuel.VehicleId == vehicleId));
    }

    public Task<bool> UpdateAsync(Fuel fuel)
    {
        var index = _fuels.FindIndex(existingFuel => existingFuel.Id == fuel.Id);

        if (index < 0)
        {
            return Task.FromResult(false);
        }

        _fuels[index] = fuel;

        return Task.FromResult(true);
    }
}
