using Microsoft.AspNetCore.Mvc;
using OTEL.AccountsApi.Dtos.RequestDto;
using OTEL.AccountsApi.Services;

namespace OTEL.AccountsApi.Api.v1;

[Route("api/v1/accounts")]
[ApiController]
public class ManageAccountsController(IAccountsService accountsService): ControllerBase
{
    // Todo: 
    // Implement otel with sql server
    // Implement otel with rabbit mq consumer

    [HttpPost("debit")]
    public async Task<IActionResult> DebitAccount([FromBody]DebitAccountRequestDto payload )
    {
        var resultDebitAccountResponse = await accountsService.DebitAccount(payload.FromAccount, payload.AmountInEuro);
        
        if (!resultDebitAccountResponse) return new UnprocessableEntityObjectResult("Something went wrong!");

        return Ok($"Account Debited, TransactionId: {Guid.NewGuid()}");
    }
}