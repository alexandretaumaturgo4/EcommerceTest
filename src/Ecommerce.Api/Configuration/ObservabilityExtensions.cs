using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;

namespace Ecommerce.Api.Configuration;

public static class ObservabilityExtensions
{
    private const string ServiceName = "Ecommerce.Api";

    public static WebApplicationBuilder AddObservability(this WebApplicationBuilder builder)
    {
        // Serilog como provider de logging (sink: console).
        builder.Host.UseSerilog((context, loggerConfiguration) => loggerConfiguration
            .ReadFrom.Configuration(context.Configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console());

        // OpenTelemetry basico: traces e metrics da ASP.NET Core exportados para o console.
        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(ServiceName))
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation()
                .AddConsoleExporter())
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddConsoleExporter());

        return builder;
    }
}
