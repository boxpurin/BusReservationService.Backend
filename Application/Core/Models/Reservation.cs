using BusReservationService.Domain.Entity;
using BusReservationService.Domain.ValueObject.ReservationStatus;
using BusReservationService.Domain.ValueObject.Unit;
namespace BusReservationService.Models;

public class ReservationModel
{
    public Guid Id { get; set; }
    public ReservationNumberUnit ReservationNumber { get; set; }
    public string ParkingLotName { get; set; } = string.Empty;
    public ReservationStatus ReservationStatus { get; set; }
    public DateTimeOffset IncomingDateTime { get; set; }
    public DateTimeOffset OutgoingDateTime { get; set; }
    public string BusCampanyName { get; set; } = string.Empty;

    public ReservationModel(){}

    public ReservationModel(ReservationEntity reservation, ParkingLotEntity parkingLot)
    {
        Id = reservation.Id;
        ReservationNumber = reservation.ReservationNumber;
        ParkingLotName = parkingLot.ParkingLotName;
        IncomingDateTime = reservation.IncomingDateTime;
        OutgoingDateTime = reservation.OutgoingDateTime;
        ReservationStatus = reservation.ReservationStatus;
        BusCampanyName = reservation.BusCampanyName;
    }
}