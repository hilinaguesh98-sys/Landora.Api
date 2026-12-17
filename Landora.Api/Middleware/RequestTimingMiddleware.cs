using System.Diagnostics;

namespace Landora.Api.Middleware;

public sealed class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    public RequestTimingMiddleware(
        RequestDelegate next,
        ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            var elapsedMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
            var logLevel = elapsedMilliseconds > 1000
                ? LogLevel.Warning
                : LogLevel.Information;

            _logger.Log(
                logLevel,
                "HTTP {Method} {Path} returned {StatusCode} in {ElapsedMilliseconds:F2} ms (CorrelationId: {CorrelationId})",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                elapsedMilliseconds,
                context.TraceIdentifier);
        }
    }
}
