using System.Data;
using Dapper;
using Application.Core.Services.Interface.Administrator;
using BusReservationService.Database.Interface;
using BusReservationService.Database.Table;
using BusReservationService.Domain.Repository;
using BusReservationService.Domain.ValueObject.AccountRole;
using BusReservationService.Share;
using BusReservationService.Share.Utils.Error;
using BusReservationService.Infra.Database;
using BusReservationService;

public class AdministratorReservationCommandService(
    IReservationRepository reservationRepository,
    IAccountRepository accountRoleRepository,
    IUnitOfWork unit) : IAdministratorReservationCommandService
{

    public async Task<ApplicationResult<int, ApplicationErrorInfo>> DeleteReservationAsync(Guid adminAccountId, Guid reservationId)
    {

        await unit.BeginAsync();

        try
        {
            var adminAccount = await accountRoleRepository.FindByAccountIdAsync(adminAccountId);

            if (adminAccount is null)
            {
                await unit.RollbackAsync();
                return new Err<int, ApplicationErrorInfo>(
                    ApplicationServiceError.AccountNotFound
                );
            }

            if (adminAccount.AccountRole != AccountRole.Admin)
            {
                await unit.RollbackAsync();
                return new Err<int, ApplicationErrorInfo>(
                    ApplicationServiceError.Forbidden
                );
            }
            var lockedReservation = await reservationRepository.FindByReservationIdForUpdateAsync(reservationId);

            if (lockedReservation is null)
            {
                await unit.RollbackAsync();
                return new Err<int, ApplicationErrorInfo>(
                    ApplicationServiceError.ReservationNotFound
                );
            }

            var result = await reservationRepository.DeleteByReservationIdAsync(lockedReservation.Id);

            await unit.CommitAsync();

            return new Ok<int, ApplicationErrorInfo>(result ? 1 : 0);
        }
        catch
        {
            await unit.RollbackAsync();
            return new Err<int, ApplicationErrorInfo>(
                ApplicationServiceError.InternalServerError
            );
        }
    }
}