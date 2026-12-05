using BusReservationService.Database.Enums;
using BusReservationService.Domain.Entity;
using BusReservationService.Domain.ValueObject.Unit;
using BusReservationService.Share;

namespace BusReservationService.Database.Table;

internal class ReservationTable : IConvertibleToDomain<ReservationEntity>
{
    public Guid Id { get; set; }
    public ReservationNumberUnit ReservationNumber { get; set; }
    public Guid AccountId { get; set; }
    public Guid ParkingLotId { get; set; }
    public DateTimeOffset IncomingDateTime { get; set; }
    public DateTimeOffset OutgoingDateTime { get; set; }
    public ReservationStatus ReservationStatus { get; set; }
    public string BusCampanyName {get; set;} = string.Empty;
    public DateTimeOffset? CanceledAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public ReservationEntity ToDomain()
    {
        return ReservationEntity
        .FromSnapshot(
            Id,
            ReservationNumber,
            AccountId,
            ParkingLotId,
            IncomingDateTime,
            OutgoingDateTime,
            ReservationStatus.ToDomain(),
            BusCampanyName,
            CanceledAt
        );
    }
}
