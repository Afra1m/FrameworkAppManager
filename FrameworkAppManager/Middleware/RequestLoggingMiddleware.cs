namespace Task1Framework.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Items["CorrelationId"]?.ToString() ?? "unknown";
        var method = context.Request.Method;
        var path = context.Request.Path;

        _logger.LogInformation("--> {Method} {Path} [CorrId: {CorrelationId}]", method, path, correlationId);

        await _next(context);

        _logger.LogInformation("<-- {Method} {Path} -> {StatusCode} [CorrId: {CorrelationId}]",
            method, path, context.Response.StatusCode, correlationId);
    }
}