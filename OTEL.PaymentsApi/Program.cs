using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OTEL.Core;
using OTEL.PaymentsApi.Extensions;
using OTEL.Shared.Observability.Extensions;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddObservability(ActivitySourceNames.PaymentsApi, "1.0");


builder.Services.ConfigureOpenTelemetryTracerProvider(provider => { provider.AddConsoleExporter().AddOtlpExporter(); });

// register http clients
builder.Services.RegisterHttpClients(builder.Configuration);

// register singleton services
builder.Services.RegisterSingletonServices();


var app = builder.Build();


// Configure the HTTP request pipeline.
app.MapControllers();
app.UseHttpsRedirection();
app.Run();