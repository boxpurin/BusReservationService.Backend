using System.Data;
using BusReservationService.Database.Repository;
using BusReservationService.Database.Service;
using BusReservationService.Database.Table;
using BusReservationService.Database.Test.Utils;
using BusReservationService.Domain.Entity;
using BusReservationService.Domain.Repository;
using BusReservationService.Domain.ValueObject.Prefecture;
using BusReservationService.Domain.ValueObject.ReservationStatus;
using BusReservationService.Services.Interface;
using Shouldly;
using Dapper;
using Microsoft.Extensions.Configuration;
using Respawn;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;
using Infra.Database.Test.Utils;
using BusReservationService.Infra.Database;

namespace BusReservationService.Database.Test.Repositories;

public class ReservationRepositoryTest : IClassFixture<DatabaseFixture>, IAsyncLifetime
{
    private readonly DatabaseFixture _fixture;
    private IDatabaseService? dbService = null;
    private Respawner? _respawner = null;

    private readonly AccountEntity _existAccount = AccountEntity.CreateUserRoleAccount
    (
        "test@example.com", 
        [0x1, 0x2, 0x3, 0x4] , 
        [0x0, 0x1, 0x2, 0x3] 
    );

    private readonly AccountEntity _notExistAccount = AccountEntity.CreateUserRoleAccount
    (
        "NotExist@example.com", 
        [0x1, 0x2, 0x3, 0x4] , 
        [0x0, 0x1, 0x2, 0x3] 
    );


    private readonly ParkingLotEntity _existParkingLot = ParkingLotEntity.CreateNewParkingLotEntity
    (
        "Test駐車場", "1234567", 
        Prefecture.Tokyo, "東京都千代田区1-1-1",
        "06-1234-1234", null, 20, 10, false ,true
    );
    private readonly ParkingLotEntity _notExistParkingLot = ParkingLotEntity.CreateNewParkingLotEntity
    (
        "Test駐車場", "1234567", 
        Prefecture.Tokyo, "東京都千代田区1-1-1",
        "06-1234-1234", null, 20, 10, false ,true
    );

    
    private readonly ReservationEntity[] ArrangeReservations;

    public ReservationRepositoryTest(DatabaseFixture fixture)
    {
        _fixture = fixture;
        
        
        var inComing = DateTimeOffset.UtcNow;
        inComing = inComing.AddTicks(-(inComing.Ticks % TimeSpan.TicksPerMinute));
        var OutGoing = inComing.AddHours(12);

        ArrangeReservations = new[] {
        ReservationEntity.CreateNewReservation
        (
            ReservationNumberUtil.Create(1),
            _existAccount.Id,
            _existParkingLot.Id,
            inComing,
            OutGoing,
            "Testバス1"
        ), 
        ReservationEntity.CreateNewReservation
        (
            ReservationNumberUtil.Create(2),
            _existAccount.Id,
            _existParkingLot.Id,
            inComing,
            OutGoing,
            "Testバス2"
        )};
    }

    public async ValueTask InitializeAsync()
    {
        var inMemorySettings = new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = _fixture.ConnectionString
        };

        IConfiguration _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();
            
        dbService = new NpgsqlDatabaseService(_configuration);
        dbService.ConfigureMappings();
        
        using var conn = dbService.CreateConnection();
        conn.Open();

        // 初回のみRespawnerを初期化
        if (_respawner == null)
        {
            _respawner = await Respawner.CreateAsync(
                (System.Data.Common.DbConnection)conn, 
                new RespawnerOptions{
                    DbAdapter = DbAdapter.Postgres,
                    TablesToIgnore = new Respawn.Graph.Table[] { 
                        "prefectures",
                    }
            });
        }

        // 1. 全テーブルのデータを空にする
        await _respawner.ResetAsync((System.Data.Common.DbConnection)conn);

        // 2. データ追加
        var tx = conn.BeginTransaction();
        var _ = await conn.ExecuteAsync(
        """
            INSERT INTO public.accounts 
            (id, email, password_hash, password_salt, account_status, account_role)
            VALUES 
            (@Id, @Email, @PasswordHash, @PasswordSalt, @AccountStatus, @AccountRole);
        """, 
        _existAccount);

        _ = await conn.ExecuteAsync(
        """
            INSERT INTO parking_lots(
                id, display_name, prefecture_id, zip_code, street_address, phone_number, fax_number,
                max_capacity, reservation_capacity, is_allows_boarding_alighting, is_active
            )
            VALUES (
                @Id, @ParkingLotName, @Prefecture, @ZipCode, @StreetAddress, @PhoneNumber, @FaxNumber,
                @MaxCapacity, @ReservationCapacity, @IsAllowsBoardingAlighting, @IsActive
            );
        """, 
        _existParkingLot);
        tx.Commit();

        conn.Close();
    }

    [Fact]
    public async Task AddNewReservation_Test()
    {
        using var session = await CreateConnectionAsync();
        IReservationRepository reservationRepository = new ReservationRepository(
            session
        );
        var expected = ArrangeReservations.First();
        
        var added = await reservationRepository.AddAsync(expected);

        var inserted = await session.Connection.QuerySingleOrDefaultAsync<ReservationTable>("""
            SELECT * FROM reservations
            WHERE id = @Id
        """, added);

        inserted!.ToDomain().ShouldBeEquivalentTo(added);

        expected = ReservationEntity.CreateNewReservation
        (
            ReservationNumberUtil.Create(3),
            _notExistAccount.Id,
            _existParkingLot.Id,
            expected.IncomingDateTime,
            expected.OutgoingDateTime,
            "Testバス"
        );
        
        Func<Task> act = async () => await reservationRepository.AddAsync(expected);
        await act.ShouldThrowAsync<Npgsql.PostgresException>();

    }

    [Fact]
    public async Task UpdateReservation_Test()
    {
        using var conn = await CreateConnectionAsync();
        IReservationRepository reservationRepository = new ReservationRepository(
            conn
        );

        var inComing = DateTimeOffset.UtcNow;
        inComing = inComing.AddTicks(-(inComing.Ticks % TimeSpan.TicksPerMinute));
        var OutGoing = inComing.AddHours(12);

        var arrange = ArrangeReservations.First();

        var table = await conn.Connection.QueryFirstAsync<ReservationTable>(
            """
            INSERT INTO reservations ( 
            id, reservation_number, account_id, parking_lot_id,
            incoming_datetime, outgoing_datetime, 
            reservation_status, bus_campany_name, canceled_at
            ) VALUES 
            (@Id, @ReservationNumber, @AccountId, @ParkingLotId, 
            @IncomingDateTime, @OutGoingDateTime, 
            @ReservationStatus, @BusCampanyName, 
            @CanceledAt) 
            RETURNING * ;
            """
        , arrange);

        var expect = ReservationEntity.FromSnapshot(
            table.Id,
            table.ReservationNumber,
            table.AccountId,
            table.ParkingLotId,
            table.IncomingDateTime,
            table.OutgoingDateTime.AddHours(-6),
            ReservationStatus.Canceled,
            table.BusCampanyName,
            DateTimeOffset.UtcNow
        );

        var updated = await reservationRepository.UpdateAsync(expect);

        var inserted = await conn.Connection.QuerySingleOrDefaultAsync<ReservationTable>("""
            SELECT * FROM reservations
            WHERE id = @Id
        """, updated);

        inserted!.ToDomain().ShouldBeEquivalentTo(updated);
        
    }

    [Fact]
    public async Task FindByReservationIdAsyncTest()
    {
        using var dbSession = await CreateConnectionAsync();
        IReservationRepository reservationRepository = new ReservationRepository(
            dbSession
        );

        var inComing = DateTimeOffset.UtcNow;
        inComing = inComing.AddTicks(-(inComing.Ticks % TimeSpan.TicksPerMinute));
        var OutGoing = inComing.AddHours(12);

        var arrange = ArrangeReservations.First();

        var table = await dbSession.Connection.QueryFirstAsync<ReservationTable>(
            """
            INSERT INTO reservations ( 
            id, reservation_number, account_id, parking_lot_id,
            incoming_datetime, outgoing_datetime, 
            reservation_status, bus_campany_name, canceled_at
            ) VALUES 
            (@Id, @ReservationNumber, @AccountId, @ParkingLotId, 
            @IncomingDateTime, @OutGoingDateTime, 
            @ReservationStatus, @BusCampanyName, 
            @CanceledAt) 
            RETURNING * ;
            """
        , arrange);

        var exist = await reservationRepository.FindByReservationIdAsync(arrange.Id);
        exist.ShouldNotBeNull();
        exist.Id.ShouldBe(arrange.Id);

        // 適当な存在しないIDを流す
        var notExist = await reservationRepository.FindByReservationIdAsync(_notExistAccount.Id);
        notExist.ShouldBeNull();
    }

    [Fact]
    public async Task FindByAccountIdAsyncTest()
    {        
        using var dbSession = await CreateConnectionAsync();
        IReservationRepository reservationRepository = new ReservationRepository(
            dbSession
        );

        var inComing = DateTimeOffset.UtcNow;
        inComing = inComing.AddTicks(-(inComing.Ticks % TimeSpan.TicksPerMinute));
        var OutGoing = inComing.AddHours(12);

        var tables = await dbSession.Connection.ExecuteAsync(
            """
            INSERT INTO reservations ( 
            id, reservation_number, account_id, parking_lot_id,
            incoming_datetime, outgoing_datetime, 
            reservation_status, bus_campany_name, canceled_at
            ) VALUES 
            (@Id, @ReservationNumber, @AccountId, @ParkingLotId, 
            @IncomingDateTime, @OutGoingDateTime, 
            @ReservationStatus, @BusCampanyName, 
            @CanceledAt) ;
            """
        , ArrangeReservations, dbSession.Transaction);

        var exists = await reservationRepository.FindByAccountIdAsync(_existAccount.Id);
        exists.ShouldNotBeNull();
        exists.Length.ShouldBe(ArrangeReservations.Length);

        // 適当な存在しないIDを流す
        var notExist = await reservationRepository.FindByAccountIdAsync(_notExistAccount.Id);
        notExist.ShouldBeEmpty();
    }

    [Fact]
    public async Task FindByParkingLotIdAsyncTest()
    {        
        using var dbSession = await CreateConnectionAsync();
        IReservationRepository reservationRepository = new ReservationRepository(
            dbSession
        );

        var tables = await dbSession.Connection.ExecuteAsync(
            """
            INSERT INTO reservations ( 
            id, reservation_number, account_id, parking_lot_id,
            incoming_datetime, outgoing_datetime, 
            reservation_status, bus_campany_name, canceled_at
            ) VALUES 
            (@Id, @ReservationNumber, @AccountId, @ParkingLotId, 
            @IncomingDateTime, @OutGoingDateTime, 
            @ReservationStatus, @BusCampanyName, 
            @CanceledAt) ;
            """
        , ArrangeReservations, dbSession.Transaction);

        var exists = await reservationRepository.FindByParkingLotIdAsync(_existParkingLot.Id);
        exists.ShouldNotBeNull();
        exists.Length.ShouldBe(ArrangeReservations.Length);

        // 適当な存在しないIDを流す
        var notExist = await reservationRepository.FindByParkingLotIdAsync(_notExistParkingLot.Id);
        notExist.ShouldBeEmpty();
    }

    [Fact]
    public async Task FindOverlappingByParkingLotIdAsyncTest()
    {
        using var dbSession = await CreateConnectionAsync();
        IReservationRepository reservationRepository = new ReservationRepository(dbSession);

        var otherParkingLot = ParkingLotEntity.CreateNewParkingLotEntity(
            "Other Test駐車場", "7654321",
            Prefecture.Tokyo, "東京都千代田区2-2-2",
            "06-4321-4321", null, 20, 10, false, true
        );

        await dbSession.Connection.ExecuteAsync(
            """
            INSERT INTO parking_lots(
                id, display_name, prefecture_id, zip_code, street_address, phone_number, fax_number,
                max_capacity, reservation_capacity, is_allows_boarding_alighting, is_active
            )
            VALUES (
                @Id, @ParkingLotName, @Prefecture, @ZipCode, @StreetAddress, @PhoneNumber, @FaxNumber,
                @MaxCapacity, @ReservationCapacity, @IsAllowsBoardingAlighting, @IsActive
            );
            """,
            otherParkingLot
        , dbSession.Transaction);

        var from = new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.Zero);
        var to = from.AddHours(1);
        var reservations = new[]
        {
            ReservationEntity.CreateNewReservation(ReservationNumberUtil.Create(1),_existAccount.Id, _existParkingLot.Id, from.AddMinutes(-30), from.AddMinutes(30), "Before overlap"),
            ReservationEntity.CreateNewReservation(ReservationNumberUtil.Create(2), _existAccount.Id, _existParkingLot.Id, from.AddMinutes(15), from.AddMinutes(45), "Inside overlap"),
            ReservationEntity.CreateNewReservation(ReservationNumberUtil.Create(3), _existAccount.Id, _existParkingLot.Id, from.AddHours(-1), to.AddHours(1), "Contains interval"),
            ReservationEntity.CreateNewReservation(ReservationNumberUtil.Create(4), _existAccount.Id, _existParkingLot.Id, from.AddHours(-1), from, "Ends at start"),
            ReservationEntity.CreateNewReservation(ReservationNumberUtil.Create(5), _existAccount.Id, _existParkingLot.Id, to, to.AddHours(1), "Starts at end"),
            ReservationEntity.CreateNewReservation(ReservationNumberUtil.Create(6), _existAccount.Id, _existParkingLot.Id, from.AddMinutes(20), from.AddMinutes(40), "Canceled"),
            ReservationEntity.CreateNewReservation(ReservationNumberUtil.Create(7), _existAccount.Id, otherParkingLot.Id, from.AddMinutes(20), from.AddMinutes(40), "Other parking lot"),
        };
        reservations[5].Cancel();

        await dbSession.Connection.ExecuteAsync(
            """
            INSERT INTO reservations (
                id, reservation_number, account_id, parking_lot_id, incoming_datetime, outgoing_datetime,
                reservation_status, bus_campany_name, canceled_at
            )
            VALUES (
                @Id, @ReservationNumber, @AccountId, @ParkingLotId, @IncomingDateTime, @OutGoingDateTime,
                @ReservationStatus, @BusCampanyName, @CanceledAt
            );
            """,
            reservations
        , dbSession.Transaction);

        var overlaps = await reservationRepository.FindOverlappingByParkingLotIdAsync(
            _existParkingLot.Id,
            from,
            to
        );

        overlaps.Length.ShouldBe(3);
        overlaps.Select(x => x.Id).ShouldContain(reservations[0].Id);
        overlaps.Select(x => x.Id).ShouldContain(reservations[1].Id);
        overlaps.Select(x => x.Id).ShouldContain(reservations[2].Id);
        overlaps.Select(x => x.Id).ShouldNotContain(reservations[3].Id);
        overlaps.Select(x => x.Id).ShouldNotContain(reservations[4].Id);
        overlaps.Select(x => x.Id).ShouldNotContain(reservations[5].Id);
        overlaps.Select(x => x.Id).ShouldNotContain(reservations[6].Id);
    }

    [Fact]
    public async Task DeleteReservation_Test()
    {       
        using var dbSession = await CreateConnectionAsync();
        IReservationRepository reservationRepository = new ReservationRepository(
            dbSession
        );
        
        var tables = await dbSession.Connection.ExecuteAsync(
            """
            INSERT INTO reservations ( 
            id, reservation_number, account_id, parking_lot_id,
            incoming_datetime, outgoing_datetime, 
            reservation_status, bus_campany_name, canceled_at
            ) VALUES 
            (@Id, @ReservationNumber, @AccountId, @ParkingLotId, 
            @IncomingDateTime, @OutGoingDateTime, 
            @ReservationStatus, @BusCampanyName, 
            @CanceledAt) ;
            """
        , ArrangeReservations, dbSession.Transaction);

        var target = ArrangeReservations.First();

        var result = await reservationRepository.DeleteByReservationIdAsync(target.Id);
        result.ShouldBeTrue();
        
        result = await reservationRepository.DeleteByReservationIdAsync(target.Id);
        result.ShouldBeFalse();
        
    }

    public async Task<DbSession> CreateConnectionAsync(string[]? seedSqlPaths = null)
    {
        var conn = dbService!.CreateConnection();
        var dbSession = new DbSession(conn);
        dbService!.ConfigureMappings();
        await dbSession.BeginAsync();

        if (seedSqlPaths is not null)
        {
            foreach(var path in seedSqlPaths)
            {
                var seedSqlPath = Path.GetFullPath(path);
                var seedSql = await File.ReadAllTextAsync(seedSqlPath);
                await conn.ExecuteAsync(seedSql, transaction: dbSession.Transaction);
            }
        }

        return dbSession;
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}