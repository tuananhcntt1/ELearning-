using System.Security.Claims;
using Serilog;
using Serilog.Events;

namespace ELearningAPI.WebAPI.Extensions;

public static class SerilogExtensions
{
    public static WebApplicationBuilder AddSerilog(this WebApplicationBuilder builder)
    {
        // Clear default logging providers
        builder.Logging.ClearProviders();

        // Configure Serilog
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .CreateLogger();

        // Use Serilog for logging
        builder.Host.UseSerilog(Log.Logger);

        return builder;
    }

    public static WebApplication UseSerilogRequestLogging(this WebApplication app)
    {
        app.UseSerilogRequestLogging(options =>
        {
            options.MessageTemplate =
                "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
            options.GetLevel = GetLogLevel;
            options.EnrichDiagnosticContext = EnrichFromRequest;
        });

        return app;
    }

    private static LogEventLevel GetLogLevel(HttpContext ctx, double _, Exception? ex) =>
        ex != null ? LogEventLevel.Error
        : ctx.Response.StatusCode > 499 ? LogEventLevel.Error
        : ctx.Response.StatusCode > 399 ? LogEventLevel.Warning
        : LogEventLevel.Information;

    private static void EnrichFromRequest(
        IDiagnosticContext diagnosticContext,
        HttpContext httpContext
    )
    {
        var request = httpContext.Request;

        diagnosticContext.Set("RequestHost", request.Host.Value ?? "Unknown");
        diagnosticContext.Set("RequestScheme", request.Scheme);
        diagnosticContext.Set(
            "RemoteIpAddress",
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
        );
        diagnosticContext.Set("UserAgent", request.Headers.UserAgent.FirstOrDefault() ?? "Unknown");

        if (httpContext.User.Identity?.IsAuthenticated == true)
        {
            var userId =
                httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? httpContext.User.FindFirst("sub")?.Value
                ?? httpContext.User.FindFirst("id")?.Value
                ?? "Unknown";

            diagnosticContext.Set("UserId", userId);
            diagnosticContext.Set("UserName", httpContext.User.Identity.Name ?? "Unknown");
        }

        if (request.ContentLength.HasValue)
        {
            diagnosticContext.Set("RequestLength", request.ContentLength.Value);
        }

        diagnosticContext.Set("ContentType", httpContext.Response.ContentType ?? "Unknown");
    }
}
