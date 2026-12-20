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
                return ApplicationResult.Error(
                    ApplicationServiceError.AccountNotFound
                );
            }

            await session.CommitAsync();

            return ApplicationResult.Ok(new UserProfile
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
            return ApplicationResult.Error(
                ApplicationServiceError.InternalServerError
            );
        }
    }
}