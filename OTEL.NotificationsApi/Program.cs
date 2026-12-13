using OpenTelemetry.Trace;
using OTEL.Core;
using OTEL.Shared.Observability.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddObservability(ActivitySourceNames.NotificationsApi, "1.0");
builder.Services.ConfigureOpenTelemetryTracerProvider(provider =>
{
    provider
        .AddConsoleExporter()
        .AddOtlpExporter(options =>
        {
            options.Endpoint = new Uri(builder.Configuration.GetRequiredSection("Oltp").GetValue<string>("OtlpEndpoint"));
        });
});



var app = builder.Build();



// Configure the HTTP request pipeline.
app.MapControllers();
app.UseHttpsRedirection();
app.Run();