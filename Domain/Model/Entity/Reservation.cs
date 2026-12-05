using BusReservationService.Domain.ValueObject.ReservationStatus;
using BusReservationService.Domain.ValueObject.Unit;

namespace BusReservationService.Domain.Entity;

public class ReservationEntity
{
    public Guid Id { get; private set; }
    public ReservationNumberUnit ReservationNumber { get; private set; }
    public Guid AccountId { get; private set; }
    public Guid ParkingLotId { get; private set; }
    public DateTimeOffset IncomingDateTime { get; private set; }
    public DateTimeOffset OutgoingDateTime { get; private set; }
    public ReservationStatus ReservationStatus { get; private set; }
    public string BusCampanyName { get; private set; }
    public DateTimeOffset? CanceledAt { get; private set; }

    private ReservationEntity(
        Guid id,
        ReservationNumberUnit reservationNumber,
        Guid accountId,
        Guid parkingLotId,
        DateTimeOffset inComingDateTime,
        DateTimeOffset outGoingDateTime,
        ReservationStatus reservationStatus,
        string busCampanyName,
        DateTimeOffset? canceledAt
    )
    {
        Id = id;
        ReservationNumber = reservationNumber;
        AccountId = accountId;
        ParkingLotId = parkingLotId;
        IncomingDateTime = inComingDateTime;
        OutgoingDateTime = outGoingDateTime;
        ReservationStatus = reservationStatus;
        BusCampanyName = busCampanyName;
        CanceledAt = canceledAt;
    }

    public static ReservationEntity CreateNewReservation(
        ReservationNumberUnit reservationNumber,
        Guid accountId,
        Guid parkingLotId,
        DateTimeOffset inComingDateTimeOffset,
        DateTimeOffset outGoingDateTimeOffset,
        string busCampanyName)
    {
        return new ReservationEntity(
            Guid.CreateVersion7(),
            reservationNumber,
            accountId,
            parkingLotId,
            inComingDateTimeOffset,
            outGoingDateTimeOffset,
            ReservationStatus.Confirmed,
            busCampanyName,
            null
        );
    }
    
    public static ReservationEntity FromSnapshot(
        Guid id,
        ReservationNumberUnit reservationNumber,
        Guid accountId,
        Guid parkingLotId,
        DateTimeOffset inComingDateTimeOffset,
        DateTimeOffset outGoingDateTimeOffset,
        ReservationStatus reservationStatus,
        string busCampanyName,
        DateTimeOffset? canceledAt)
    {
        return new ReservationEntity(
            id,
            reservationNumber,
            accountId,
            parkingLotId,
            inComingDateTimeOffset,
            outGoingDateTimeOffset,
            reservationStatus,
            busCampanyName,
            canceledAt
        );
    }

    public void Confirm()
    {
        ReservationStatus = ReservationStatus.Confirmed;
    }

    public void Cancel()
    {
        ReservationStatus = ReservationStatus.Canceled;
        CanceledAt = DateTimeOffset.UtcNow;
    }
}