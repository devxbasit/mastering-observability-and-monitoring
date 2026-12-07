using Microsoft.AspNetCore.Mvc;
using OTEL.PaymentsApi.Services;

namespace OTEL.PaymentsApi.Api.v1;

[Route("api/v1/payments")]
[ApiController]
public class ManagePaymentsController(IPaymentsService paymentService, INotificationService notificationService): ControllerBase
{
    
    [HttpPost("transfer")]
    public async Task<IActionResult> AddNewPayment([FromBody] AddNewPaymentRequestDto requestDto)
    {
        var resultPaymentResponse = await paymentService.ProcessPayment(requestDto);

        if (!resultPaymentResponse)
        {
            return Ok("Something went wrong while processing the payment!");
        }

        var resultNotificationResponse = await notificationService.SendNotification(Guid.NewGuid());

        if (!resultNotificationResponse)
        {
            return Ok("Something went wrong during the payment.");
        }

        return Ok($"Payment of {requestDto.Amount} has been processed successfully!");
    }
}


public sealed class AddNewPaymentRequestDto
{
    public Guid FromAccount { get; set; }
    public Guid ToAccount { get; set; }
    public Decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = null!;
}