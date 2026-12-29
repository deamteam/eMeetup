using System.Data;
using Dapper;

namespace eMeetup.Common.Infrastructure.Data.DapperHandlers;

internal sealed class NullableDateTimeOffsetHandler : SqlMapper.TypeHandler<DateTimeOffset?>
{
    public override void SetValue(IDbDataParameter parameter, DateTimeOffset? value)
    {
        parameter.DbType = DbType.DateTimeOffset;
        parameter.Value = value.HasValue ? value.Value : DBNull.Value;
    }

    public override DateTimeOffset? Parse(object value)
    {
        if (value is null or DBNull) return null;

        return value switch
        {
            DateTimeOffset dto => dto,
            DateTime dt => new DateTimeOffset(DateTime.SpecifyKind(dt, DateTimeKind.Utc)),
            _ => throw new DataException($"Cannot convert {value.GetType()} to DateTimeOffset")
        };
    }
}
