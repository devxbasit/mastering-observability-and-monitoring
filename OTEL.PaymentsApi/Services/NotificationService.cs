using System.Diagnostics;
using OTEL.Core;
using OTEL.PaymentsApi.Utils;

namespace OTEL.PaymentsApi.Services;

public interface INotificationService
{
    Task<bool> SendNotification(Guid transactionId);
}

public sealed class NotificationService : INotificationService
{
    private readonly HttpClient _httpClient;
    private static readonly ActivitySource _activitySource = new(ActivitySourceNames.PaymentsApi);

    public NotificationService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient(HttpClientNames.NotificationsApiHttpClient);
    }

    public async Task<bool> SendNotification(Guid transactionId)
    {
        
        using var activity = _activitySource.StartActivity("Notify", ActivityKind.Client);
        activity?.SetTag("notification.transactionId", transactionId);
        
        try
        {
            var url = "api/v1/notifications/send";
            var payload = new { transactionId = transactionId };
            var response = await _httpClient.PostAsJsonAsync(url, payload);
            response.EnsureSuccessStatusCode();
            return true;
        }
        catch (Exception ex)
        {
            // log here
            activity?.AddException(ex);
            return false;
        }
    }
}