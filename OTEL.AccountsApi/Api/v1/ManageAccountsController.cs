using Microsoft.AspNetCore.Mvc;
using OTEL.AccountsApi.Services;

namespace OTEL.AccountsApi.Api.v1;

[Route("api/v1/accounts")]
[ApiController]
public class ManageAccountsController(IAccountsService accountsService) : ControllerBase
{
    [HttpPost("debit")]
    public async Task<IActionResult> DebitAccount([FromBody] DebitAccountRequestDto payload)
    {
        var resultDebitAccountResponse = await accountsService.DebitAccount(payload.FromAccount, payload.AmountInEuro);

        if (!resultDebitAccountResponse)
        {
            return Ok(new DebitAccountResponseDto() { IsSuccess = false, TransactionId = Guid.NewGuid() });
        }

        return Ok(new DebitAccountResponseDto() { IsSuccess = true, TransactionId = Guid.NewGuid() });
    }
}


public sealed class DebitAccountRequestDto
{
    public Guid FromAccount { get; set; }
    public decimal AmountInEuro { get; set; }
}

public sealed class DebitAccountResponseDto
{
    public bool IsSuccess { get; set; }
    public Guid TransactionId { get; set; }
}