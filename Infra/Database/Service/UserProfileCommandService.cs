using BusReservationService.Share;
using BusReservationService.Share.Utils.Error;
using BusReservationService.Services.Interface;
using System.Data;
using BusReservationService.Domain.Repository;
using Dapper;
using BusReservationService.Domain.ValueObject.AccountRole;
using BusReservationService.Domain.ValueObject.AccountStatus;
using BusReservationService.Domain.ValueObject.UserType;
using BusReservationService.Models;

namespace BusReservationService.Infra.Database.Service;

public class UserProfileCommandService(
    DbSession session,
    IAccountRepository accountRepository
) : IUserProfileCommandService
{
    public async Task<ApplicationResult<UserProfile, ApplicationErrorInfo>> UpdateUserProfileAsync(UpdateUserProfileDto dto)
    {
        try
        {
            await session.BeginAsync(IsolationLevel.ReadCommitted);

            var account = await accountRepository.FindByAccountIdAsync(dto.AccountId);
            if (account == null)
            {
                await session.RollbackAsync();
                return new Err<UserProfile, ApplicationErrorInfo>(new ApplicationErrorInfo
                {
                    Message = "Account not found.",
                    ErrorCode = "ACCOUNT_NOT_FOUND",
                    StatusCode = 404
                });
            }


            // Perform the update operation here
            // Example: await session.UpdateAsync(newProfile);
            var updatedUser = await UpdateUserAsync(dto);

            await session.CommitAsync();

            return new Ok<UserProfile, ApplicationErrorInfo>(new UserProfile
            {
                FirstName = updatedUser.FirstName,
                LastName = updatedUser.LastName,
                ZipCode = updatedUser.ZipCode,
                StreetAddress = updatedUser.StreetAddress,
                PhoneNumber = updatedUser.PhoneNumber,
                FaxNumber = updatedUser.FaxNumber
            });
        }
        catch
        {
            await session.RollbackAsync();
            return new Err<UserProfile, ApplicationErrorInfo>(new ApplicationErrorInfo
            {
                Message = "An internal server error occurred.",
                ErrorCode = "INTERNAL_SERVER_ERROR",
                StatusCode = 500
            });
        }
    }

    private async Task<UpdatedUserTableRecord> UpdateUserAsync(UpdateUserProfileDto dto)
    {
        var sql = """
        UPDATE users
        SET first_name = COALESCE(@FirstName, first_name),
            last_name = COALESCE(@LastName, last_name),
            zip_code = COALESCE(@ZipCode, zip_code),
            street_address = COALESCE(@StreetAddress, street_address),
            phone_number = COALESCE(@PhoneNumber, phone_number),
            fax_number = COALESCE(@FaxNumber, fax_number)
        WHERE account_id = @AccountId
        RETURNING first_name, last_name, zip_code, street_address, phone_number, fax_number;
        """;

        var updatedUser = await session.Connection.QuerySingleAsync<dynamic>(
            sql,
            dto,
            session.Transaction
        );

        return new UpdatedUserTableRecord
        {
            FirstName = updatedUser.first_name,
            LastName = updatedUser.last_name,
            ZipCode = updatedUser.zip_code,
            StreetAddress = updatedUser.street_address,
            PhoneNumber = updatedUser.phone_number,
            FaxNumber = updatedUser.fax_number
        };
    }

    struct UpdatedUserTableRecord
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ZipCode { get; set; }
        public string StreetAddress { get; set; }
        public string PhoneNumber { get; set; }
        public string? FaxNumber { get; set; }
    }
}
