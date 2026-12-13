using System.Diagnostics;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using OpenTelemetry;
using OTEL.PaymentsApi.Services;

namespace OTEL.PaymentsApi.Api.v1;

[Route("api/v1/payments")]
[ApiController]
public class ManagePaymentsController(IPaymentsService paymentService, INotificationService notificationService) : ControllerBase
{
    [HttpPost("new")]
    public async Task<IActionResult> AddNewPayment([FromBody] AddNewPaymentRequestDto requestDto)
    {
        Console.WriteLine($"PaymentsApi\t-> TraceId: {Activity.Current?.TraceId}, Span Id: {Activity.Current?.SpanId}, ParentSpanId {Activity.Current?.ParentSpanId}, Incoming TraceParent Header: {Request.Headers[HeaderNames.TraceParent]}, Incoming Baggage Header: {Request.Headers[HeaderNames.Baggage]}");

        var transactionId = Guid.NewGuid();
        Baggage.SetBaggage("request.priority", "high");
        Baggage.SetBaggage("request.payment.channel", "mobile-app");
        
        var resultPaymentResponse = await paymentService.ProcessPayment(requestDto);

        if (!resultPaymentResponse) return Ok(new AddNewPaymentResponseDto() { IsSuccess = false, TransactionId = transactionId, Message = "Something went wrong while processing the payment!" });

        var resultNotificationResponse = await notificationService.SendNotification(transactionId);

        if (!resultNotificationResponse) return Ok(new AddNewPaymentResponseDto() { IsSuccess = false, TransactionId = transactionId, Message = "Something went wrong while processing the payment!" });

        return Ok(new AddNewPaymentResponseDto() { IsSuccess = true, TransactionId = transactionId, Message = $"Payment of {requestDto.Amount} {requestDto.CurrencyCode.Trim().ToUpper()} has been processed successfully!" });
    }
}

public sealed class AddNewPaymentRequestDto
{
    public Guid AccountNumber { get; set; }
    public Decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = null!;
}

public sealed class AddNewPaymentResponseDto
{
    public bool IsSuccess { get; set; }
    public Guid TransactionId { get; set; }
    public string? Message { get; set; } = null!;
}