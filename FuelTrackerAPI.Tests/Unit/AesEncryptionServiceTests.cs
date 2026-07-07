using FuelTrackerAPI.Security;
using Microsoft.Extensions.Configuration;

namespace FuelTrackerAPI.Tests.Unit;

public sealed class AesEncryptionServiceTests
{
    [Fact]
    public void Encrypt_AndDecrypt_RestoresOriginalValue()
    {
        var service = new AesEncryptionService(BuildConfiguration());

        var encrypted = service.Encrypt("12345678901");
        var decrypted = service.Decrypt(encrypted);

        Assert.NotEqual("12345678901", encrypted);
        Assert.Equal("12345678901", decrypted);
    }

    private static IConfiguration BuildConfiguration()
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Encryption:Key"] = "unit-test-encryption-key"
            })
            .Build();
    }
}
