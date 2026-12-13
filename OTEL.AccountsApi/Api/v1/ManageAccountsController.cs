using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using OTEL.AccountsApi.Services;

namespace OTEL.AccountsApi.Api.v1;

[Route("api/v1/accounts")]
[ApiController]
public class ManageAccountsController(IAccountsService accountsService) : ControllerBase
{
    [HttpPost("debit")]
    public async Task<IActionResult> DebitAccount([FromBody] DebitAccountRequestDto debitAccountRequestDto)
    {
        Console.WriteLine($"AccountsApi\t-> TraceId: {Activity.Current?.TraceId}, Span Id: {Activity.Current?.SpanId}, ParentSpanId {Activity.Current?.ParentSpanId}, Incoming TraceParent Header: {Request.Headers[HeaderNames.TraceParent]}, Incoming Baggage Header: {Request.Headers[HeaderNames.Baggage]}");

        var resultDebitAccountResponse = await accountsService.DebitAccount(debitAccountRequestDto.AccountNumber, debitAccountRequestDto.AmountInDollar);

        if (!resultDebitAccountResponse)
        {
            return Ok(new DebitAccountResponseDto() { IsSuccess = false, TransactionId = Guid.NewGuid() });
        }

        if (debitAccountRequestDto.AmountInDollar % 2 != 0) await Task.Delay(2000); 

        return Ok(new DebitAccountResponseDto() { IsSuccess = true, TransactionId = Guid.NewGuid() });
    }
}


public sealed class DebitAccountRequestDto
{
    public Guid AccountNumber { get; set; }
    public decimal AmountInDollar { get; set; }
}

public sealed class DebitAccountResponseDto
{
    public bool IsSuccess { get; set; }
    public Guid TransactionId { get; set; }
}