using System.Data;
using BusReservationService.Database.Interface;
using BusReservationService.Models;
using BusReservationService.Services.Interface;
using Dapper;

namespace BusReservationService.Infra.Database.Service.Query;

/// <summary>
/// アカウント情報とユーザー情報をまとめたデータを取得するサービス
/// </summary>
/// <param name="context">データベース接続</param>
public class AccountUserQueryService(IDbContext context)
: IAccountUserQueryService
{
    public async Task<AccountUserModel?> GetModelByAccountIdAsync(Guid accountId)
    {
        context.EnsureConnectionOpen();

        string sql = """
        SELECT a.id AS "AccountId", 
        a.email,
        a.password_hash,
        a.password_salt,
        u.first_name,
        u.last_name,
        u.zip_code,
        u.street_address,
        u.phone_number,
        u.fax_number,
        a.account_role,
        a.account_status,
        u.user_type
        FROM public.accounts AS a
        LEFT JOIN public.users AS u
        ON a.id = u.account_id
        WHERE a.id = @AccountId
        """;

        var model = await context.Connection.QuerySingleOrDefaultAsync<AccountUserModel>(
            sql, 
            new { AccountId = accountId },
            context.Transaction
        );

        return model;
    }

    public async Task<AccountUserModel?> GetModelByEmailAsync(string email)
    {
        context.EnsureConnectionOpen();

        string sql = """
        SELECT a.id AS "AccountId",
        a.email,
        a.password_hash,
        a.password_salt,
        u.first_name,
        u.last_name,
        u.zip_code,
        u.street_address,
        u.phone_number,
        u.fax_number,
        a.account_role,
        a.account_status,
        u.user_type
        FROM public.accounts AS a
        LEFT JOIN public.users AS u
        ON a.id = u.account_id
        WHERE a.email = @Email
        """;

        var model = await context.Connection.QuerySingleOrDefaultAsync<AccountUserModel>(
            sql, 
            new { Email = email },
            context.Transaction
        );

        return model;
    }
}