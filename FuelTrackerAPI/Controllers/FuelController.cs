using System.Security.Claims;
using FuelTrackerAPI.Dtos;
using FuelTrackerAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FuelTrackerAPI.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Basic,User")]
[Route("api/[controller]")]
public class FuelController(IFuelService fuelService, IVehicleService vehicleService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetByVehicleId([FromQuery] Guid vehicleId)
    {
        if (!await CanAccessVehicle(vehicleId))
        {
            return Forbid();
        }

        var fuels = await fuelService.GetByVehicleIdAsync(vehicleId);

        return Ok(fuels);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var fuel = await fuelService.GetByIdAsync(id);

        if (fuel is null)
        {
            return NotFound();
        }

        return await CanAccessVehicle(fuel.VehicleId) ? Ok(fuel) : Forbid();
    }

    [HttpPost]
    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> Create(FuelDto request)
    {
        if (!await CanAccessVehicle(request.VehicleId))
        {
            return Forbid();
        }

        var id = await fuelService.CreateAsync(request);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> UpdateById(Guid id, UpdateFuelDto request)
    {
        var fuel = await fuelService.GetByIdAsync(id);

        if (fuel is null)
        {
            return NotFound();
        }

        if (!await CanAccessVehicle(fuel.VehicleId) || !await CanAccessVehicle(request.VehicleId))
        {
            return Forbid();
        }

        var updated = await fuelService.UpdateByIdAsync(id, request);

        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> DeleteById(Guid id)
    {
        var fuel = await fuelService.GetByIdAsync(id);

        if (fuel is null)
        {
            return NotFound();
        }

        if (!await CanAccessVehicle(fuel.VehicleId))
        {
            return Forbid();
        }

        var deleted = await fuelService.DeleteByIdAsync(id);

        return deleted ? NoContent() : NotFound();
    }

    private async Task<bool> CanAccessVehicle(Guid vehicleId)
    {
        var vehicle = await vehicleService.GetByIdAsync(vehicleId);

        if (vehicle is null)
        {
            return false;
        }

        if (User.IsInRole("Admin"))
        {
            return true;
        }

        return Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId)
            && currentUserId == vehicle.UserId;
    }
}
