using BusReservationService.Database.Enums;
using BusReservationService.Domain.Entity;
using BusReservationService.Share;


namespace BusReservationService.Database.Table;


internal class AccountTable : IConvertibleToDomain<AccountEntity>
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public byte[] PasswordHash { get; set; } = [];
    public byte[] PasswordSalt { get; set; } = [];
    public AccountRole AccountRole { get; set; }
    public AccountStatus AccountStatus { get; set; }
    public DateTimeOffset? ActivatedAt { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public AccountEntity ToDomain()
    {
        return new AccountEntity(
            Id,
            Email,
            PasswordHash,
            PasswordSalt,
            AccountRole.ToDomain(),
            AccountStatus.ToDomain(),
            LastLoginAt,
            ActivatedAt
        );
    }
}
