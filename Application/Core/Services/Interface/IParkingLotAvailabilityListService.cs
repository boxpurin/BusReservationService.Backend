using BusReservationService.Application.Core.Models;
using BusReservationService.Share;
using BusReservationService.Share.Utils.Error;

namespace BusReservationService.Application.Core.Services.Interface;

public interface IParkingLotAvailabilityListService
{
    Task<ApplicationResult<ParkingLotAvailability, ApplicationErrorInfo>> GetDailyAvailabilityAsync(Guid parkingLotId, DateOnly date);
}

public sealed class ParkingLotAvailabilityOptions
{
    public ParkingLotAvailabilityOptions()
    {
        IncomingBuffer = TimeSpan.Zero;
        // スロット一つ分をバッファとして設定
        OutgoingBuffer = TimeSpan.FromMinutes(30);
    }
    public TimeSpan SlotInterval { get; init; } = TimeSpan.FromMinutes(15);
    public TimeSpan IncomingBuffer { get; init; }
    public TimeSpan OutgoingBuffer { get; init; }
}