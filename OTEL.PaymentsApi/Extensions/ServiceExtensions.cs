using OTEL.PaymentsApi.Services;
using OTEL.PaymentsApi.Utils;

namespace OTEL.PaymentsApi.Extensions;

public static class ServiceExtensions
{

    public static IServiceCollection RegisterHttpClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient(HttpClientNames.AccountsApiHttpClient, client => { client.BaseAddress = new Uri(configuration.GetRequiredSection("Integrations:Accounts:AccountsApiBaseUrl").Value); });
        services.AddHttpClient(HttpClientNames.CurrencyConversionApiHttpClient, client => { client.BaseAddress = new Uri(configuration.GetRequiredSection("Integrations:CurrencyConversions:CurrencyConversionApiBaseUrl").Value); });
        services.AddHttpClient(HttpClientNames.NotificationsApiHttpClient, client => { client.BaseAddress = new Uri(configuration.GetRequiredSection("Integrations:Notifications:NotificationApiBaseUrl").Value); });
        
        return services;
    }
    
    public static IServiceCollection RegisterSingletonServices(this IServiceCollection services)
    {
        services.AddSingleton<INotificationService, NotificationService>();
        services.AddSingleton<IPaymentsService, PaymentService>();

        return services;
    }
    
}