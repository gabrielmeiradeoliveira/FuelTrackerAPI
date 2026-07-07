using FuelTrackerAPI.Repositories;
using FuelTrackerAPI.Security;
using FuelTrackerAPI.Tests.Fakes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace FuelTrackerAPI.Tests.Integration;

public sealed class FuelTrackerApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configurationBuilder) =>
        {
            configurationBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Database:RunMigrations"] = "false",
                ["Jwt:Issuer"] = "FuelTrackerAPI",
                ["Jwt:Audience"] = "FuelTrackerAPI",
                ["Jwt:Key"] = "change-this-development-jwt-key-with-at-least-32-characters",
                ["Jwt:ExpiresInMinutes"] = "120",
                ["Encryption:Key"] = "integration-test-encryption-key"
            });
        });

        builder.ConfigureServices(services =>
        {
            var passwordHasher = new PasswordHasher();

            services.RemoveAll<IFuelRepository>();
            services.RemoveAll<IUserRepository>();
            services.RemoveAll<IVehicleRepository>();

            services.AddSingleton<IFuelRepository, InMemoryFuelRepository>();
            services.AddSingleton<IVehicleRepository, InMemoryVehicleRepository>();
            services.AddSingleton<IUserRepository>(_ => new InMemoryUserRepository([
                new()
                {
                    Id = TestUsers.AdminId,
                    Name = "Admin",
                    Email = "admin@test.local",
                    PasswordHash = passwordHasher.Hash("admin123"),
                    Role = FuelTrackerAPI.Enums.UserRoleEnum.Admin,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = TestUsers.UserId,
                    Name = "User",
                    Email = "user@test.local",
                    PasswordHash = passwordHasher.Hash("user123"),
                    Role = FuelTrackerAPI.Enums.UserRoleEnum.User,
                    CreatedAt = DateTime.UtcNow
                }
            ]));
        });

        builder.ConfigureLogging(logging =>
        {
            logging.ClearProviders();
        });
    }
}
