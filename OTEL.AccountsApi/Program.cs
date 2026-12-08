using OpenTelemetry.Trace;
using OTEL.AccountsApi.Services;
using OTEL.Core;
using OTEL.Shared.Observability.Extensions;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

// setup core observability
builder.Services.AddObservability(ActivitySourceNames.AccountsApi, "1.0");

// Setup exporter
builder.Services.ConfigureOpenTelemetryTracerProvider(provider =>
{
    provider
        .AddConsoleExporter()
        .AddOtlpExporter();
});

builder.Services.AddControllers();
builder.Services.AddTransient<IAccountsService, AccountsService>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.MapControllers();
app.UseHttpsRedirection();
app.Run();