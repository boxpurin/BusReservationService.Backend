using System.Data;
using BusReservationService.Database.Service;
using BusReservationService.Database.Test.Utils;
using BusReservationService.Database.TypeHandlers;
using Dapper;
using Microsoft.Extensions.Configuration;
using Moq;
using Shouldly;
using Xunit;

namespace BusReservationService.Database.Test.TypeHandlers;

public class UtcDateTimeOffsetTypeHandlerTest(DatabaseFixture fixture) : IClassFixture<DatabaseFixture>
{
    private readonly UtcDateTimeOffsetTypeHandler _handler = new();

    [Fact]
    public void SetValue_ShouldConvertNonUtcOffsetToUtc()
    {
        var mockParam = new Mock<IDbDataParameter>();
        mockParam.SetupAllProperties();

        var jst = new DateTimeOffset(2026, 1, 1, 9, 0, 0, TimeSpan.FromHours(9));
        var expectedUtc = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        _handler.SetValue(mockParam.Object, jst);

        mockParam.Object.Value.ShouldBe(expectedUtc);
        ((DateTimeOffset)mockParam.Object.Value!).Offset.ShouldBe(TimeSpan.Zero);
        mockParam.Object.DbType.ShouldBe(DbType.DateTimeOffset);
    }

    [Fact]
    public void Parse_ShouldReturnUtcDateTimeOffset_FromUtcDateTime()
    {
        var utcDt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var expected = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var result = _handler.Parse(utcDt);

        result.ShouldBe(expected);
        result.Offset.ShouldBe(TimeSpan.Zero);
    }

    [Fact]
    public void Parse_ShouldReturnUtcDateTimeOffset_FromNonUtcDateTimeOffset()
    {
        var jst = new DateTimeOffset(2026, 1, 1, 9, 0, 0, TimeSpan.FromHours(9));
        var expected = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var result = _handler.Parse(jst);

        result.ShouldBe(expected);
        result.Offset.ShouldBe(TimeSpan.Zero);
    }

    [Fact]
    public async Task DapperWithNpgsql_ShouldAcceptNonUtcDateTimeOffsetAndNullable()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = fixture.ConnectionString
            })
            .Build();

        var dbService = new NpgsqlDatabaseService(configuration);
        using var conn = dbService.CreateConnection();
        conn.Open();

        var jst = new DateTimeOffset(2026, 1, 1, 9, 0, 0, TimeSpan.FromHours(9));
        DateTimeOffset? nullableJst = jst;
        DateTimeOffset? nullValue = null;
        var expectedUtc = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var result = await conn.QuerySingleAsync<(DateTimeOffset Value, DateTimeOffset? NullableValue, DateTimeOffset? NullValue)>(
            "SELECT @Val::timestamptz AS Value, @NullableVal::timestamptz AS NullableValue, @NullVal::timestamptz AS NullValue;",
            new { Val = jst, NullableVal = nullableJst, NullVal = nullValue }
        );

        result.Value.ShouldBe(expectedUtc);
        result.Value.Offset.ShouldBe(TimeSpan.Zero);
        result.NullableValue.ShouldBe(expectedUtc);
        result.NullableValue!.Value.Offset.ShouldBe(TimeSpan.Zero);
        result.NullValue.ShouldBeNull();
    }
}
