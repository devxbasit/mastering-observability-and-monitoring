using System.Data;
using System.Diagnostics;
using Dapper;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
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
        using var activity = _activitySource.StartActivity("DebitAccount");
        activity?.SetTag("account.operation", "debit");
        
        try
        {
            var connectionString = _configuration.GetRequiredSection("ConnectionStrings").GetValue<string>("AccountsDbConnectionString");
            await using var connection = new SqlConnection(connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@AccountId", accountNumber, DbType.Guid);
            parameters.Add("@Amount", amountInDollar, DbType.Decimal);
            
            var result = await connection.QuerySingleOrDefaultAsync<Accounts>("DebitAccount", parameters, commandType: CommandType.StoredProcedure);
            
            var operationStatus = result!.AccountId == "1";
            activity?.SetTag("account.operation.debit.status", operationStatus);
            activity?.SetTag("account.operation.debit.status.return-id", result.AccountId);
            
            if (operationStatus)
            {
                activity?.SetTag("account.operation.debit.status.message", "ok");
                activity?.SetStatus(ActivityStatusCode.Ok, "Account Debited!");
                return operationStatus;
            }

            var debitErrorReason = result.AccountId switch
            {
                "-1" => "Invalid Account Number",
                "-2" => "Insufficient Balance",
                "-3" => "Invalid Debit Amount",
                _ => "Unknown Error!"
            }; 
            
            activity?.SetTag("account.operation.debit.status.message", debitErrorReason);
            activity?.AddEvent(new ActivityEvent("AccountDebitFailed"));
            activity?.SetStatus(ActivityStatusCode.Error, "Debit Failed!");
            return operationStatus;
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            activity?.AddException(ex);
            throw;
        }
    }
}