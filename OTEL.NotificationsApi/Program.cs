using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OTEL.Core;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services
    .AddOpenTelemetry()
    .ConfigureResource(resource =>
    {
        var serviceName = "NotificationsApi";
        var serviceVersion = "1.0.0";
        resource.AddService(serviceName: serviceName, serviceVersion: serviceVersion);
    })
    .WithTracing(tracing =>
    {
        tracing
            .AddSource(ActivitySourceNames.NotificationsApi)
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddConsoleExporter()
            .AddOtlpExporter(); // traces go out over OTLP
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