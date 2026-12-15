using System.Data;
using BusReservationService.Database.Interface;
using BusReservationService.Domain.Repository;
using BusReservationService.Models;
using BusReservationService.Services.Interface;
using BusReservationService.Share;
using BusReservationService.Share.Utils.Error;
using Dapper;

namespace BusReservationService.Infra.Database.Service.Query;

public class UserProfileQueryService(
    DbSession session,
    IUserRepository userRepository
) : IUserProfileQueryService
{
    public async Task<ApplicationResult<UserProfile, ApplicationErrorInfo>> GetUserProfileByAccountIdAsync(Guid accountId)
    {
        try
        {
            await session.BeginAsync();
            var user = await userRepository.FindByAccountIdAsync(accountId);
            if (user == null)
            {
                return new Err<UserProfile, ApplicationErrorInfo>(
                    ApplicationServiceError.AccountNotFound
                );
            }

            await session.CommitAsync();

            return new Ok<UserProfile, ApplicationErrorInfo>(new UserProfile
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                ZipCode = user.ZipCode,
                StreetAddress = user.StreetAddress,
                PhoneNumber = user.PhoneNumber,
                FaxNumber = user.FaxNumber
            });
        }
        catch
        {
            await session.RollbackAsync();
            return new Err<UserProfile, ApplicationErrorInfo>(
                ApplicationServiceError.InternalServerError
            );
        }
    }
}