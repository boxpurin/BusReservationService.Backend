using BusReservationService.Domain.ValueObject.AccountRole;
using BusReservationService.Domain.ValueObject.AccountStatus;
using BusReservationService.Domain.ValueObject.UserType;
using BusReservationService.Models;
using BusReservationService.Share;
using BusReservationService.Share.Utils.Error;

namespace BusReservationService.Services.Interface;

public interface IUserProfileCommandService
{
    Task<ApplicationResult<UserProfile, ApplicationErrorInfo>> UpdateUserProfileAsync(UpdateUserProfileDto dto);
    }
        
public record UpdateUserProfileDto(
    Guid AccountId,
    string? FirstName,
    string? LastName,
    string? ZipCode,
    string? StreetAddress,
    string? PhoneNumber,
    string? FaxNumber
)
{
    public UpdateUserProfileDto(Guid accountId, UserProfile newProfile)
        : this(
            accountId,
            newProfile.FirstName,
            newProfile.LastName,
            newProfile.ZipCode,
            newProfile.StreetAddress,
            newProfile.PhoneNumber,
            newProfile.FaxNumber
        )
    {
        
    }
}