using System.Data;
using Dapper;
using FuelTrackerAPI.Enums;

namespace FuelTrackerAPI.Data;

public sealed class UserRoleEnumHandler : SqlMapper.TypeHandler<UserRoleEnum>
{
    public override UserRoleEnum Parse(object value)
    {
        return value switch
        {
            UserRoleEnum role => role,
            string text when Enum.TryParse<UserRoleEnum>(text, ignoreCase: true, out var role) => role,
            _ => throw new DataException($"Invalid user role value: {value}")
        };
    }

    public override void SetValue(IDbDataParameter parameter, UserRoleEnum value)
    {
        parameter.DbType = DbType.String;
        parameter.Value = value.ToString();
    }
}
