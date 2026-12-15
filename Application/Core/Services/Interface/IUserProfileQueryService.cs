using BusReservationService.Models;
using BusReservationService.Share;
using BusReservationService.Share.Utils.Error;

namespace BusReservationService.Services.Interface;

public interface IUserProfileQueryService
{
    Task<ApplicationResult<UserProfile, ApplicationErrorInfo>> GetUserProfileByAccountIdAsync(Guid accountId);
}