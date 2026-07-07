using FuelTrackerAPI.Dtos;
using FuelTrackerAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FuelTrackerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserDto request)
    {
        var response = await authService.RegisterAsync(request);

        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto request)
    {
        var response = await authService.LoginAsync(request);

        return response is null ? Unauthorized() : Ok(response);
    }
}
