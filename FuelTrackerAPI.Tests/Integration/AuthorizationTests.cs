using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FuelTrackerAPI.Dtos;

namespace FuelTrackerAPI.Tests.Integration;

public sealed class AuthorizationTests : IClassFixture<FuelTrackerApiFactory>
{
    private readonly HttpClient _client;

    public AuthorizationTests(FuelTrackerApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task UsersEndpoint_ReturnsUnauthorized_WhenTokenIsMissing()
    {
        var response = await _client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UsersEndpoint_AllowsAdminToken()
    {
        var token = await LoginAndGetToken("admin@test.local", "admin123");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UsersEndpoint_ForbidsUserToken()
    {
        var token = await LoginAndGetToken("user@test.local", "user123");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private async Task<string> LoginAndGetToken(string email, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = email,
            Password = password
        });

        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();

        return auth?.Token ?? throw new InvalidOperationException("Login did not return a token.");
    }
}
