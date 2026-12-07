using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OTEL.Core;
using OTEL.PaymentsApi.Services;
using OTEL.PaymentsApi.Utils;


var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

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



builder.Services
    .AddOpenTelemetry()
    .ConfigureResource(resource =>
    {
        var serviceName = "PaymentsApi";
        var serviceVersion = "1.0.0";
        resource.AddService(serviceName: serviceName, serviceVersion: serviceVersion);
    })
    .WithTracing(tracing =>
    {
        tracing
            .AddSource(ActivitySourceNames.PaymentsApi)
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddConsoleExporter()
            .AddOtlpExporter();
    });
    // .WithMetrics(metrics =>
    // {
    //     metrics
    //         .AddAspNetCoreInstrumentation()
    //         .AddHttpClientInstrumentation()
    //         .AddRuntimeInstrumentation()
    //         .AddConsoleExporter()
    //         .AddPrometheusExporter();  
    // });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.UseHttpsRedirection();

//app.MapPrometheusScrapingEndpoint();  // https://current-api-base-url/metrics

app.Run();

