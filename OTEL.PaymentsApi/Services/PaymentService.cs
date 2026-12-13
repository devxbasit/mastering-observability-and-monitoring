using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenTelemetry.Trace;
using OTEL.Core;
using OTEL.PaymentsApi.Api.v1;
using OTEL.PaymentsApi.Utils;

namespace OTEL.PaymentsApi.Services;

public interface IPaymentsService
{
    Task<bool> ProcessPayment(AddNewPaymentRequestDto requestDto);
}

public sealed class PaymentService(IConfiguration _configuration, IHttpClientFactory _httpClientFactory) : IPaymentsService
{
    private static readonly ActivitySource _activitySource = new(ActivitySourceNames.PaymentsApi);

    public async Task<bool> ProcessPayment(AddNewPaymentRequestDto requestDto)
    {   
        using var activity = _activitySource.StartActivity("ProcessPayment", ActivityKind.Internal);
        activity?.SetTag("payment.amount", requestDto.Amount);
        activity?.SetTag("payment.account", requestDto.AccountNumber);

        try
        {
            var isValidPaymentRequest = await ValidatePaymentRequest(requestDto);

            if (!isValidPaymentRequest)
            {
                activity?.SetTag("validation.result", "error");
                activity?.SetStatus(ActivityStatusCode.Error, "validation failed");
                return false;
            }

            var amountInUsd = await GetCurrencyConversionToUsd(requestDto.CurrencyCode, requestDto.Amount);
            var isAccountDebited = await DebitAccount(requestDto.AccountNumber, amountInUsd);

            if (isAccountDebited)
                activity?.SetStatus(ActivityStatusCode.Ok, "Account Debited Successfully!");
            else
                activity?.SetStatus(ActivityStatusCode.Ok, "Account Debit failed!");
            
            activity?.AddEvent(new ActivityEvent("Payment Completed"));

            return isAccountDebited;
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
        activity?.SetTag("payment.amount", requestDto.Amount);

        if (requestDto.Amount <= 0)
        {
            await Task.CompletedTask;
            return false;
        }

        activity?.AddEvent(new ActivityEvent("Validation completed"));
        return true;
    }

    private async Task<Decimal> GetCurrencyConversionToUsd(string incomingCurrencyCode, decimal incomingAmount)
    {
        var client = _httpClientFactory.CreateClient(HttpClientNames.CurrencyConversionApiHttpClient);

        var apiRoute = $"v6/a1769efa4e2f8f67a8acadf3/pair/{incomingCurrencyCode.Trim().ToUpper()}/USD/{incomingAmount.ToString().Trim()}";
        var response = await client.GetAsync(apiRoute);
        response.EnsureSuccessStatusCode();

        var resultExchangeRateResponse = await response.Content.ReadFromJsonAsync<ExchangeRateResponseDto>();
        return resultExchangeRateResponse.ConversionResult;
    }

    private async Task<bool> DebitAccount(Guid accountNumber, decimal amountInDollar)
    {
        var client = _httpClientFactory.CreateClient(HttpClientNames.AccountsApiHttpClient);

        var payload = new DebitAccountRequestDto() { AccountNumber = accountNumber, AmountInDollar = amountInDollar };

        var resultDebitAccountResponse = await client.PostAsJsonAsync("api/v1/accounts/debit", payload);
        resultDebitAccountResponse.EnsureSuccessStatusCode();

        var debitAccountResponseDto = await resultDebitAccountResponse.Content.ReadFromJsonAsync<DebitAccountResponseDto>();

        return debitAccountResponseDto?.IsSuccess ?? false;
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

public sealed class ExchangeRateResponseDto
{
    [JsonPropertyName("result")] public string Result { get; set; }
    [JsonPropertyName("error-type")] public string? ErrorType { get; set; }
    [JsonPropertyName("base_code")] public string? BaseCode { get; set; }
    [JsonPropertyName("target_code")] public string? TargetCode { get; set; }
    [JsonPropertyName("conversion_rate")] public decimal ConversionRate { get; set; }
    [JsonPropertyName("conversion_result")] public decimal ConversionResult { get; set; }
}
