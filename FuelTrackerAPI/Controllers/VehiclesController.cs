using System.Security.Claims;
using FuelTrackerAPI.Dtos;
using FuelTrackerAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FuelTrackerAPI.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Basic,User")]
[Route("api/[controller]")]
public sealed class VehiclesController(IVehicleService vehicleService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetByUserId([FromQuery] Guid userId)
    {
        if (!CanAccessUser(userId))
        {
            return Forbid();
        }

        var vehicles = await vehicleService.GetByUserIdAsync(userId);

        return Ok(vehicles);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var vehicle = await vehicleService.GetByIdAsync(id);

        if (vehicle is null)
        {
            return NotFound();
        }

        return CanAccessUser(vehicle.UserId) ? Ok(vehicle) : Forbid();
    }

    [HttpPost]
    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> Create(VehicleDto request)
    {
        if (!CanAccessUser(request.UserId))
        {
            return Forbid();
        }

        var id = await vehicleService.CreateAsync(request);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> Update(Guid id, UpdateVehicleDto request)
    {
        var vehicle = await vehicleService.GetByIdAsync(id);

        if (vehicle is null)
        {
            return NotFound();
        }

        if (!CanAccessUser(vehicle.UserId) || !CanAccessUser(request.UserId))
        {
            return Forbid();
        }

        var updated = await vehicleService.UpdateAsync(id, request);

        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var vehicle = await vehicleService.GetByIdAsync(id);

        if (vehicle is null)
        {
            return NotFound();
        }

        if (!CanAccessUser(vehicle.UserId))
        {
            return Forbid();
        }

        var deleted = await vehicleService.DeleteAsync(id);

        return deleted ? NoContent() : NotFound();
    }

    private bool CanAccessUser(Guid userId)
    {
        if (User.IsInRole("Admin"))
        {
            return true;
        }

        return Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId)
            && currentUserId == userId;
    }
}
