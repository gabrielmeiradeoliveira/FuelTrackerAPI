using FuelTrackerAPI.Dtos;
using FuelTrackerAPI.Security;
using FuelTrackerAPI.Services;
using FuelTrackerAPI.Tests.Fakes;
using Microsoft.Extensions.Configuration;

namespace FuelTrackerAPI.Tests.Unit;

public sealed class VehicleServiceTests
{
    [Fact]
    public async Task CreateAsync_EncryptsRenavamBeforeSaving()
    {
        var repository = new InMemoryVehicleRepository();
        var service = new VehicleService(repository, BuildEncryptionService());

        await service.CreateAsync(new VehicleDto
        {
            UserId = Guid.NewGuid(),
            Name = "Carro",
            Renavam = "12345678901"
        });

        Assert.NotNull(repository.LastCreated);
        Assert.NotNull(repository.LastCreated.RenavamEncrypted);
        Assert.NotEqual("12345678901", repository.LastCreated.RenavamEncrypted);
    }

    private static IEncryptionService BuildEncryptionService()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Encryption:Key"] = "unit-test-encryption-key"
            })
            .Build();

        return new AesEncryptionService(configuration);
    }
}
