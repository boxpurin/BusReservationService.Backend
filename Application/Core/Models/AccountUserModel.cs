using BusReservationService.Domain.ValueObject.AccountRole;
using BusReservationService.Domain.ValueObject.AccountStatus;
using BusReservationService.Domain.ValueObject.UserType;

namespace BusReservationService.Models;
public class AccountUserModel
{
    public Guid AccountId { get; set; }
    public string Email { get; set; } = string.Empty;
    public byte[] PasswordHash { get; set; } = [];
    public byte[] PasswordSalt { get; set; } = [];
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? ZipCode { get; set; }
    public string? StreetAddress { get; set; }
    public string? PhoneNumber { get; set; }
    public string? FaxNumber { get; set; }
    public AccountRole AccountRole { get; set; }
    public AccountStatus AccountStatus { get; set; }
    public UserType? UserType { get; set; }

    public AccountUserModel()
    {}
}
