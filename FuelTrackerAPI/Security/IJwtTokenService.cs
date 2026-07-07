using FuelTrackerAPI.Domain;

namespace FuelTrackerAPI.Security;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}
