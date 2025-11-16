using System.Diagnostics;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using ELearningAPI.Application.Common;

namespace ELearningAPI.WebAPI.Middlewares;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    private readonly HashSet<string> _sensitiveHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Authorization",
        "Cookie",
        "Set-Cookie",
        "X-API-Key",
        "X-Auth-Token",
    };

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var requestId = Activity.Current?.Id ?? context.TraceIdentifier;
        var stopwatch = Stopwatch.StartNew();

        var logModel = new RequestLogModel
        {
            RequestId = requestId,
            Method = context.Request.Method,
            Path = context.Request.Path,
            QueryString = context.Request.QueryString.Value ?? string.Empty,
            UserAgent = context.Request.Headers.UserAgent.ToString(),
            RemoteIpAddress = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown",
            RequestTime = DateTime.UtcNow,
            Headers = GetSafeHeaders(context.Request.Headers),
        };

        // Get user information if authenticated
        if (context.User.Identity?.IsAuthenticated == true)
        {
            logModel.UserId =
                context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            logModel.UserName =
                context.User.FindFirst(ClaimTypes.Name)?.Value
                ?? context.User.FindFirst(ClaimTypes.Email)?.Value
                ?? string.Empty;
        }

        // Capture request body for POST/PUT/PATCH
        if (ShouldLogRequestBody(context.Request))
        {
            logModel.RequestBody = await CaptureRequestBodyAsync(context.Request);
            logModel.RequestSize = logModel.RequestBody?.Length;
        }

        // Capture response
        var originalResponseBody = context.Response.Body;
        using var responseBodyStream = new MemoryStream();
        context.Response.Body = responseBodyStream;

        try
        {
            await _next(context);

            stopwatch.Stop();
            logModel.ResponseTimeMs = stopwatch.ElapsedMilliseconds;
            logModel.StatusCode = context.Response.StatusCode;

            // Capture response body if needed
            if (ShouldLogResponseBody(context.Response))
            {
                responseBodyStream.Seek(0, SeekOrigin.Begin);
                logModel.ResponseBody = await new StreamReader(responseBodyStream).ReadToEndAsync();
                logModel.ResponseSize = logModel.ResponseBody?.Length;
            }

            // Copy response back to original stream
            responseBodyStream.Seek(0, SeekOrigin.Begin);
            await responseBodyStream.CopyToAsync(originalResponseBody);

            LogRequest(logModel);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            logModel.ResponseTimeMs = stopwatch.ElapsedMilliseconds;
            logModel.StatusCode = context.Response.StatusCode;
            logModel.ErrorMessage = ex.Message;
            logModel.StackTrace = ex.StackTrace;

            LogRequestWithError(logModel, ex);
            throw;
        }
        finally
        {
            context.Response.Body = originalResponseBody;
        }
    }

    private Dictionary<string, string> GetSafeHeaders(IHeaderDictionary headers)
    {
        var safeHeaders = new Dictionary<string, string>();

        foreach (var header in headers)
        {
            if (!_sensitiveHeaders.Contains(header.Key))
            {
                safeHeaders[header.Key] = string.Join(", ", header.Value.ToArray());
            }
            else
            {
                safeHeaders[header.Key] = "[REDACTED]";
            }
        }

        return safeHeaders;
    }

    private static bool ShouldLogRequestBody(HttpRequest request)
    {
        return request.Method is "POST" or "PUT" or "PATCH"
            && request.ContentLength > 0
            && request.ContentLength < 1024 * 1024
            && // Max 1MB
            request.ContentType?.Contains("application/json") == true;
    }

    private static bool ShouldLogResponseBody(HttpResponse response)
    {
        return response.StatusCode >= 400
            || (
                response.ContentType?.Contains("application/json") == true
                && response.ContentLength < 1024 * 100
            ); // Max 100KB for success responses
    }

    private static async Task<string?> CaptureRequestBodyAsync(HttpRequest request)
    {
        try
        {
            request.EnableBuffering();
            var buffer = new byte[request.ContentLength ?? 0];
            await request.Body.ReadAsync(buffer);
            request.Body.Position = 0;

            return Encoding.UTF8.GetString(buffer);
        }
        catch
        {
            return null;
        }
    }

    private void LogRequest(RequestLogModel logModel)
    {
        var logLevel =
            logModel.StatusCode >= 500 ? LogLevel.Error
            : logModel.StatusCode >= 400 ? LogLevel.Warning
            : LogLevel.Information;

        _logger.Log(
            logLevel,
            "HTTP {Method} {Path} responded {StatusCode} in {ResponseTime}ms. User: {UserId}, IP: {RemoteIpAddress}. {@RequestLog}",
            logModel.Method,
            logModel.Path,
            logModel.StatusCode,
            logModel.ResponseTimeMs,
            logModel.UserId,
            logModel.RemoteIpAddress,
            logModel
        );
    }

    private void LogRequestWithError(RequestLogModel logModel, Exception exception)
    {
        _logger.LogError(
            exception,
            "HTTP {Method} {Path} failed with {StatusCode} in {ResponseTime}ms. User: {UserId}, IP: {RemoteIpAddress}. {@RequestLog}",
            logModel.Method,
            logModel.Path,
            logModel.StatusCode,
            logModel.ResponseTimeMs,
            logModel.UserId,
            logModel.RemoteIpAddress,
            logModel
        );
    }
}
