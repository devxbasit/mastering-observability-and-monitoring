namespace OTEL.AccountsApi.Services;

public interface IAccountsService
{
    public Task<bool> DebitAccount(Guid fromAccount, Guid toAccount, decimal amountInEuro);
    
}

public class AccountsService : IAccountsService
{
    public Task<bool> DebitAccount(Guid fromAccount, Guid toAccount, decimal amountInEuro)
    {
        throw new NotImplementedException();
    }
}