using Microsoft.AspNetCore.Mvc;
using OTEL.PaymentsApi.Services;

namespace OTEL.PaymentsApi.Api.v1;

[Route("api/v1/payments")]
[ApiController]
public class ManagePaymentsController(IPaymentsService paymentService, INotificationService notificationService) : ControllerBase
{

    [HttpPost("transfer")]
    public async Task<IActionResult> AddNewPayment([FromBody] AddNewPaymentRequestDto requestDto)
    {
        var transactionId = Guid.NewGuid();
        var resultPaymentResponse = await paymentService.ProcessPayment(requestDto);
        
        if (!resultPaymentResponse) return Ok(new AddNewPaymentResponseDto() { IsSuccess = false, TransactionId = transactionId, Message = "Something went wrong while processing the payment!" });
        
        var resultNotificationResponse = await notificationService.SendNotification(transactionId);

        if (!resultNotificationResponse) return Ok(new AddNewPaymentResponseDto() { IsSuccess = false, TransactionId = transactionId, Message = "Something went wrong while processing the payment!" });
        
        return Ok(new AddNewPaymentResponseDto() { IsSuccess = true, TransactionId = transactionId, Message = $"Payment of {requestDto.Amount} { requestDto.CurrencyCode.Trim().ToUpper() } has been processed successfully!" });
    }
}

public sealed class AddNewPaymentRequestDto
{
    public Guid FromAccount { get; set; }
    public Guid ToAccount { get; set; }
    public Decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = null!;
}

public sealed class AddNewPaymentResponseDto
{
    public bool IsSuccess { get; set; }
    public Guid TransactionId { get; set; }
    public string? Message { get; set; } = null!;
}