using FuelTrackerAPI.Dtos;
using FuelTrackerAPI.Security;
using FuelTrackerAPI.Services;
using FuelTrackerAPI.Tests.Fakes;
using Microsoft.Extensions.Configuration;

namespace FuelTrackerAPI.Tests.Unit;

public sealed class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_EncryptsCpfBeforeSaving()
    {
        var repository = new InMemoryUserRepository();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = "test",
                ["Jwt:Audience"] = "test",
                ["Jwt:Key"] = "unit-test-jwt-key-with-at-least-32-characters",
                ["Encryption:Key"] = "unit-test-encryption-key"
            })
            .Build();
        var encryptionService = new AesEncryptionService(configuration);
        var service = new AuthService(
            repository,
            new PasswordHasher(),
            encryptionService,
            new JwtTokenService(configuration));

        var response = await service.RegisterAsync(new RegisterUserDto
        {
            Name = "User",
            Email = "user@test.local",
            Password = "secure-password",
            Cpf = "12345678901"
        });
        var user = await repository.GetByIdAsync(response.UserId);

        Assert.NotNull(user);
        Assert.NotEqual("12345678901", user.CpfEncrypted);
        Assert.Equal("12345678901", encryptionService.Decrypt(user.CpfEncrypted!));
    }
}
