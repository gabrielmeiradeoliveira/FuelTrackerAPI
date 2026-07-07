using System.Data;

namespace FuelTrackerAPI.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
