using BusReservationService.Domain.Entity;
using BusReservationService.Domain.ValueObject.AccountRole;
using BusReservationService.Domain.ValueObject.AccountStatus;
using BusReservationService.Domain.ValueObject.UserType;
using BusReservationService.Models;

namespace BusReservationService.Models;

public class UserProfile
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? ZipCode { get; set; }
    public string? StreetAddress { get; set; }
    public string? PhoneNumber { get; set; }
    public string? FaxNumber { get; set; }
    public UserProfile(){}
    
    public UserProfile(AccountEntity account, UserEntity user)
    {
        FirstName = user.FirstName;
        LastName = user.LastName;
        ZipCode = user.ZipCode;
        StreetAddress = user.StreetAddress;
        PhoneNumber = user.PhoneNumber;
        FaxNumber = user.FaxNumber;
    }

    public UserProfile(AccountUserModel user)
    {
        FirstName = user.FirstName;
        LastName = user.LastName;
        ZipCode = user.ZipCode;
        StreetAddress = user.StreetAddress;
        PhoneNumber = user.PhoneNumber;
        FaxNumber = user.FaxNumber;
    }
}