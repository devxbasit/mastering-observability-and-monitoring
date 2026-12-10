using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace OTEL.Shared.Observability.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddObservability(this IServiceCollection services, string serviceName, string serviceVersion)
    {
        services.AddOpenTelemetry()
            .ConfigureResource(resource =>
            {
                resource.AddService(serviceName: serviceName, serviceVersion: serviceVersion);
            })
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddSqlClientInstrumentation()
                    .AddSource(serviceName)
                    .AddSource("System.Net.Http");
            });
        
        return services;
    }
}