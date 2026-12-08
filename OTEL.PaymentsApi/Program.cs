using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OTEL.Core;
using OTEL.PaymentsApi.Services;
using OTEL.PaymentsApi.Utils;
using OTEL.Shared.Observability.Extensions;


var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllers();


builder.Services.AddObservability(ActivitySourceNames.PaymentsApi, "1.0");
builder.Services.ConfigureOpenTelemetryTracerProvider(provider =>
{
    provider
        .AddConsoleExporter()
        .AddOtlpExporter();
});


builder.Services.AddSingleton<INotificationService, NotificationService>();
builder.Services.AddSingleton<IPaymentsService, PaymentService>();

builder.Services.AddHttpClient(HttpClientNames.NotificationApiHttpClient , client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetRequiredSection("Integrations:Notifications:NotificationApiBaseUrl").Value);
});

builder.Services.AddHttpClient(HttpClientNames.CurrencyConversionApiHttpClient , client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetRequiredSection("Integrations:CurrencyConversions:CurrencyConversionApiBaseUrl").Value);
});


var app = builder.Build();


// Configure the HTTP request pipeline.
app.MapControllers();
app.UseHttpsRedirection();
app.Run();
