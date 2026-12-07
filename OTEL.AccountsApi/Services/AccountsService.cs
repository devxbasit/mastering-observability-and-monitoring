using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using OTEL.AccountsApi.Dtos.RequestDto;
using OTEL.AccountsApi.Models;

namespace OTEL.AccountsApi.Services;

public interface IAccountsService
{
    public Task<bool> DebitAccount(Guid fromAccount, decimal amountInEuro);
}


public class AccountsService(IConfiguration configuration) : IAccountsService
{
    public async Task<bool> DebitAccount(Guid accountId, decimal amountInEuro)
    {
        var connectionString = configuration.GetRequiredSection("ConnectionStrings").GetValue<string>("AccountsDbConnectionString");

        await using var connection = new SqlConnection(connectionString);
        var parameters = new DynamicParameters();
        parameters.Add("@AccountId", accountId, DbType.Guid);
        parameters.Add("@Amount", amountInEuro, DbType.Decimal);

        var result = await connection.QuerySingleOrDefaultAsync<Accounts>("DebitAccount", parameters, commandType: CommandType.StoredProcedure);
        
        if (result.AccountId != "1")
        {
            return false;
        }
        
        return true;
    }
}