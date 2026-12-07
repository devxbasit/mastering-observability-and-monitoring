using Microsoft.AspNetCore.Mvc;
using OTEL.AccountsApi.Services;

namespace OTEL.AccountsApi.Api.v1;

[Route("api/v1/accounts")]
[ApiController]
public class ManageAccountsController(IAccountsService accountsService): ControllerBase
{
    // Todo: 
    // Implement Sql Server;
    // Implement Rabbitmq consumer;

    [HttpPost("debit")]
    public async Task<IActionResult> DebitAccount()
    {
        await accountsService.DebitAccount(Guid.NewGuid(), 10);
        return Ok("");
    }
}