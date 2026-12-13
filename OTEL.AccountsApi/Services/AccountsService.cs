using System.Data;
using System.Diagnostics;
using Dapper;
using Microsoft.Data.SqlClient;
using OTEL.AccountsApi.Models;
using OTEL.Core;

namespace OTEL.AccountsApi.Services;

public interface IAccountsService
{
    public Task<bool> DebitAccount(Guid accountNumber, decimal amountInDollar);
}

public class AccountsService(IConfiguration _configuration) : IAccountsService
{
    private readonly ActivitySource _activitySource = new ActivitySource(ActivitySourceNames.AccountsApi);

    public async Task<bool> DebitAccount(Guid accountNumber, decimal amountInDollar)
    {
        try
        {
            var connectionString = _configuration.GetRequiredSection("ConnectionStrings").GetValue<string>("AccountsDbConnectionString");
            await using var connection = new SqlConnection(connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@AccountId", accountNumber, DbType.Guid);
            parameters.Add("@Amount", amountInDollar, DbType.Decimal);

            var result = await connection.QuerySingleOrDefaultAsync<Accounts>("DebitAccount", parameters, commandType: CommandType.StoredProcedure);

            if (result.AccountId != "1")
            {
                return false;
            }

            return true;
        }
        catch
        {
            throw;
        }
    }
}