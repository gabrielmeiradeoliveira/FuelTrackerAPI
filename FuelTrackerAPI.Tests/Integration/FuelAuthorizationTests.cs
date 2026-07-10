using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FuelTrackerAPI.Dtos;
using FuelTrackerAPI.Enums;

namespace FuelTrackerAPI.Tests.Integration;

public sealed class FuelAuthorizationTests : IClassFixture<FuelTrackerApiFactory>
{
    private readonly HttpClient _client;

    public FuelAuthorizationTests(FuelTrackerApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Update_ForbidsMovingFuelEntryToAnotherUsersVehicle()
    {
        var adminToken = await LoginAndGetToken("admin@test.local", "admin123");
        var otherVehicleId = await CreateVehicle(adminToken, TestUsers.OtherUserId, "Other vehicle");

        var userToken = await LoginAndGetToken("user@test.local", "user123");
        var userVehicleId = await CreateVehicle(userToken, TestUsers.UserId, "User vehicle");
        var fuelId = await CreateFuel(userToken, userVehicleId);

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);
        var response = await _client.PutAsJsonAsync($"/api/fuel/{fuelId}", new UpdateFuelDto
        {
            VehicleId = otherVehicleId,
            FuelType = FuelTypeEnum.GasolineCommon,
            GasStation = "Station",
            TotalAmount = 100m,
            Liters = 20m,
            OdometerKm = 1000,
            FilledAt = DateTime.UtcNow
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        var getResponse = await _client.GetAsync($"/api/fuel/{fuelId}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_ForWeakPassword()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new RegisterUserDto
        {
            Name = "New User",
            Email = "new@test.local",
            Password = "short"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<string> LoginAndGetToken(string email, string password)
    {
        _client.DefaultRequestHeaders.Authorization = null;
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginDto { Email = email, Password = password });
        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();

        return auth?.Token ?? throw new InvalidOperationException("Login did not return a token.");
    }

    private async Task<Guid> CreateVehicle(string token, Guid userId, string name)
    {
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await _client.PostAsJsonAsync("/api/vehicles", new VehicleDto { UserId = userId, Name = name });
        response.EnsureSuccessStatusCode();

        return await ReadCreatedId(response);
    }

    private async Task<Guid> CreateFuel(string token, Guid vehicleId)
    {
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await _client.PostAsJsonAsync("/api/fuel", new FuelDto
        {
            VehicleId = vehicleId,
            FuelType = FuelTypeEnum.GasolineCommon,
            GasStation = "Station",
            TotalAmount = 100m,
            Liters = 20m,
            OdometerKm = 1000,
            FilledAt = DateTime.UtcNow
        });
        response.EnsureSuccessStatusCode();

        return await ReadCreatedId(response);
    }

    private static async Task<Guid> ReadCreatedId(HttpResponseMessage response)
    {
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.GetProperty("id").GetGuid();
    }
}
