using FuelTrackerAPI.Dtos;
using FuelTrackerAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FuelTrackerAPI.Controllers;

[ApiController]
[AllowAnonymous]
[EnableRateLimiting("auth")]
[Route("api/[controller]")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserDto request)
    {
        try
        {
            var response = await authService.RegisterAsync(request);

            return Ok(response);
        }
        catch (InvalidOperationException)
        {
            return Conflict(new ProblemDetails { Title = "Email already registered." });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto request)
    {
        var response = await authService.LoginAsync(request);

        return response is null ? Unauthorized() : Ok(response);
    }
}
