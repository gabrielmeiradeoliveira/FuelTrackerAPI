using System.Net;
using System.Net.Http.Json;
using FuelTrackerAPI.Dtos;
using FuelTrackerAPI.Enums;

namespace FuelTrackerAPI.Tests.Integration;

public sealed class AuthControllerTests : IClassFixture<FuelTrackerApiFactory>
{
    private readonly HttpClient _client;

    public AuthControllerTests(FuelTrackerApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_ReturnsToken_ForValidCredentials()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = "admin@test.local",
            Password = "admin123"
        });

        var content = await response.Content.ReadFromJsonAsync<AuthResponseDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(content);
        Assert.False(string.IsNullOrWhiteSpace(content.Token));
        Assert.Equal(UserRoleEnum.Admin, content.Role);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_ForInvalidCredentials()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = "admin@test.local",
            Password = "wrong"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
