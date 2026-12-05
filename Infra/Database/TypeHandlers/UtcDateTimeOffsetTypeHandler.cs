using System.Data;
using Dapper;

namespace BusReservationService.Database.TypeHandlers;

/// <summary>
/// Dapper経由でDateTimeOffsetをNpgsql(timestamptz)へ読み書きする際に一律でUTCへ変換するTypeHandler
/// </summary>
internal class UtcDateTimeOffsetTypeHandler : SqlMapper.TypeHandler<DateTimeOffset>
{
    public override void SetValue(IDbDataParameter parameter, DateTimeOffset value)
    {
        parameter.Value = value.ToUniversalTime();
        parameter.DbType = DbType.DateTimeOffset;
    }

    public override DateTimeOffset Parse(object value)
    {
        return value switch
        {
            DateTimeOffset dto => dto.ToUniversalTime(),
            DateTime dt => dt.Kind == DateTimeKind.Unspecified
                ? new DateTimeOffset(dt, TimeSpan.Zero)
                : new DateTimeOffset(dt.ToUniversalTime(), TimeSpan.Zero),
            _ => throw new DataException($"Cannot convert type {value.GetType().Name} to DateTimeOffset.")
        };
    }
}
