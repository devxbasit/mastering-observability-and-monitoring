using System.Diagnostics;
using OpenTelemetry.Trace;
using OTEL.Core;
using OTEL.PaymentsApi.Api.v1;
using OTEL.PaymentsApi.Utils;

namespace OTEL.PaymentsApi.Services;

public interface IPaymentsService
{
    Task<bool> ProcessPayment(AddNewPaymentRequestDto requestDto);
}

public sealed class PaymentService(IConfiguration configuration, IHttpClientFactory httpClientFactory) : IPaymentsService
{
    private static readonly ActivitySource _activitySource = new(ActivitySourceNames.PaymentsApi);

    public async Task<bool> ProcessPayment(AddNewPaymentRequestDto requestDto)
    {
        using var activity = _activitySource.StartActivity("ProcessPayment", ActivityKind.Internal);
        activity?.SetTag("payment.amount", requestDto.AmountInUsd);
        activity?.SetTag("payment.account.source", requestDto.FromAccount);
        activity?.SetTag("payment.account.destination", requestDto.ToAccount);

        try
        {
            var isValidPaymentRequest = await ValidatePaymentRequest(requestDto);

            if (!isValidPaymentRequest)
            {
                activity?.SetTag("validation.result", "error");
                activity?.SetStatus(ActivityStatusCode.Error, "validation failed");
                return false;
            }

            await GetCurrencyConversion(requestDto.AmountInUsd);

            activity?.AddEvent(new ActivityEvent("Payment Completed"));
            activity?.SetStatus(ActivityStatusCode.Ok, "Payment Completed Successfully!");
            return true;
        }
        catch (Exception ex)
        {
            // log here 
            activity?.AddException(ex);
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            return false;
        }
    }


    private async Task<bool> ValidatePaymentRequest(AddNewPaymentRequestDto requestDto)
    {
        using var activity = _activitySource.StartActivity("ValidatePaymentRequest", ActivityKind.Internal);
        activity?.SetTag("payment.amount", requestDto.AmountInUsd);

        if (requestDto.AmountInUsd <= 0)
        {
            await Task.CompletedTask;
            return false;
        }

        activity?.AddEvent(new ActivityEvent("Validation completed"));
        return true;
    }

    private async Task<Decimal> GetCurrencyConversion(decimal amount)
    {
        var client = httpClientFactory.CreateClient(HttpClientNames.CurrencyConversionApiHttpClient);
        var response = await client.GetAsync("v6/latest/USD");
        response.EnsureSuccessStatusCode();

        if (amount % 2 == 0) await Task.Delay(2000);

        return (decimal)20.40;
    }
}