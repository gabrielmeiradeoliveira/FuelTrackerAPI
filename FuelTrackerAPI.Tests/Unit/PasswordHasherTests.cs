using FuelTrackerAPI.Security;

namespace FuelTrackerAPI.Tests.Unit;

public sealed class PasswordHasherTests
{
    [Fact]
    public void Verify_ReturnsTrue_ForMatchingPassword()
    {
        var hasher = new PasswordHasher();

        var hash = hasher.Hash("strong-password");

        Assert.True(hasher.Verify("strong-password", hash));
    }

    [Fact]
    public void Verify_ReturnsFalse_ForDifferentPassword()
    {
        var hasher = new PasswordHasher();

        var hash = hasher.Hash("strong-password");

        Assert.False(hasher.Verify("wrong-password", hash));
    }
}
