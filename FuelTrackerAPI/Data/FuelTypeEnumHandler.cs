using System.Data;
using Dapper;
using FuelTrackerAPI.Enums;

namespace FuelTrackerAPI.Data;

public sealed class FuelTypeEnumHandler : SqlMapper.TypeHandler<FuelTypeEnum>
{
    public override FuelTypeEnum Parse(object value)
    {
        return value switch
        {
            FuelTypeEnum fuelType => fuelType,
            int number when Enum.IsDefined(typeof(FuelTypeEnum), number) => (FuelTypeEnum)number,
            short number when Enum.IsDefined(typeof(FuelTypeEnum), (int)number) => (FuelTypeEnum)number,
            long number when Enum.IsDefined(typeof(FuelTypeEnum), (int)number) => (FuelTypeEnum)number,
            string text when Enum.TryParse<FuelTypeEnum>(text, ignoreCase: true, out var fuelType) => fuelType,
            _ => throw new DataException($"Invalid fuel type value: {value}")
        };
    }

    public override void SetValue(IDbDataParameter parameter, FuelTypeEnum value)
    {
        parameter.DbType = DbType.Int32;
        parameter.Value = (int)value;
    }
}
