using BusReservationService.Services.Interface;
using BusReservationService.Models;
using BusReservationService.Share;
using BusReservationService.Share.Utils.Error;
using BusReservationService.Database.Interface;
using BusReservationService.Domain.Repository;
using BusReservationService.Util;
using System.Net;

namespace BusReservationService.Infra.Database.Service;

public class AuthUserAccountService(
    IUnitOfWork session,
    IAccountUserQueryService accountUserQueryService) : IAuthAccountService
{

    public async Task<ApplicationResult<AccountUserModel, ApplicationErrorInfo>> SignInAccountAsync(string email, string password)
    {
        await session.BeginAsync();
        var accountUser = await accountUserQueryService.GetModelByEmailAsync(email);
        if (accountUser is null)
        {
            return new Err<AccountUserModel, ApplicationErrorInfo>(new ApplicationErrorInfo{
                Message = "サインインに失敗しました。",
                ErrorCode = "SIGN_IN_FAILED",
                StatusCode = 401
            });
        }

        if(!Argon2Helper.VerifyPassword(password, accountUser.PasswordHash, accountUser.PasswordSalt))
        {
            return new Err<AccountUserModel, ApplicationErrorInfo>(new ApplicationErrorInfo{
                Message = "サインインに失敗しました。",
                ErrorCode = "SIGN_IN_FAILED",
                StatusCode = 401
            });
        }

        return new Ok<AccountUserModel, ApplicationErrorInfo>(accountUser);
    }
}