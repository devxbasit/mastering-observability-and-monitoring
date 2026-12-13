using OpenTelemetry.Trace;
using OTEL.AccountsApi.Services;
using OTEL.Core;
using OTEL.Shared.Observability.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi


builder.Services.AddObservability(ActivitySourceNames.AccountsApi, "1.0");
builder.Services.ConfigureOpenTelemetryTracerProvider(provider =>
{
    provider
        .AddConsoleExporter()
        .AddOtlpExporter(options =>
        {
            options.Endpoint = new Uri(builder.Configuration.GetRequiredSection("Oltp").GetValue<string>("OtlpEndpoint"));
        });
});


builder.Services.AddControllers();
builder.Services.AddTransient<IAccountsService, AccountsService>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.MapControllers();
app.UseHttpsRedirection();
app.Run();