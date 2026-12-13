using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using OpenTelemetry;
using OTEL.Core;

namespace OTEL.NotificationsApi.Api.V1;

[Route("api/v1/notifications")]
[ApiController]
public class ManageNotificationsController: ControllerBase
{
    private static readonly ActivitySource _activitySource = new ActivitySource(ActivitySourceNames.NotificationsApi);
    
    [HttpPost("send")]
    public async Task<IActionResult> SendNotification([FromBody] SendNotificationRequestDto requestDto)
    {
        Console.WriteLine($"NotificationsApi\t-> TraceId: {Activity.Current?.TraceId}, Span Id: {Activity.Current?.SpanId}, ParentSpanId {Activity.Current?.ParentSpanId}, Incoming TraceParent Header: {Request.Headers[HeaderNames.TraceParent]}, Incoming Baggage Header: {Request.Headers[HeaderNames.Baggage]}");

        using var activity = _activitySource?.StartActivity("SendNotifcation", ActivityKind.Internal);
        activity?.SetTag("notificationApi.transactionId", requestDto.TransactionId);

        var priority = Baggage.GetBaggage("request.priority");
        var paymentChannel = Baggage.GetBaggage("request.payment.channel");
        
        await SendNotification(priority, paymentChannel);
        return Ok(new SendNotificationResponseDto()
        {
            IsSuccess = true
        });
    }
    
    
    private async Task<bool> SendNotification(string? priority, string? paymentChannel)
    {
        Console.WriteLine($"NotificationsApi\t-> Request Priority: { priority ?? "null" }");
        Console.WriteLine($"NotificationsApi\t-> Request Payment Channel: { paymentChannel ?? "null" }");
        await Task.Delay(1000);
        await Task.CompletedTask;
        return true;    
    }
}


public sealed class SendNotificationRequestDto
{
    public Guid TransactionId { get; set; }
}


public sealed class SendNotificationResponseDto
{
    public bool IsSuccess { get; set; }
}

