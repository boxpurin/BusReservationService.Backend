
using BusReservationService.Domain.Entity;
using BusReservationService.Domain.Repository;
using BusReservationService.Models;
using BusReservationService.Services.Interface;
using BusReservationService.Util;
using BusReservationService.Share;
using BusReservationService.Share.Utils.Error;
using System.Data;
using Dapper;
using BusReservationService.Database.Interface;

namespace BusReservationService.Infra.Database.Service;

public class RegistrationAccountService(
    IUnitOfWork session,
    IAccountRepository accountRepository) : IRegistrationAccountService
{
    public async Task<ApplicationResult<AccountModel, ApplicationErrorInfo>> RegistrationAccountAsync(string email, string password)
    {
        await session.BeginAsync(IsolationLevel.ReadCommitted);

        if(await accountRepository.IsExistByEmailAsync(email))
        {
            await session.RollbackAsync();
            return ApplicationResult.Error(ApplicationServiceError.EmailAlreadyUsed);
        }
        
        var (hash, salt) = Argon2Helper.HashPassword(password);
        var newAccount = AccountEntity.CreateUserRoleAccount(email, hash, salt);
        
        newAccount.WaitForOnboard();
        
        try
        {
            var createdAccount = await accountRepository.AddAsync(newAccount);
            await session.CommitAsync();

            return ApplicationResult.Ok(new AccountModel(createdAccount));
        }
        catch
        {
            await session.RollbackAsync();
            throw;
        }
    }
}