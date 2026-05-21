using System.Text.Json;
using Task1Framework.Models;

namespace Task1Framework.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var correlationId = context.Items["CorrelationId"]?.ToString() ?? "unknown";
        var (statusCode, code, message) = exception switch
        {
            ArgumentException => (StatusCodes.Status400BadRequest, "INVALID_INPUT", exception.Message),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "NOT_FOUND", exception.Message),
            InvalidOperationException => (StatusCodes.Status409Conflict, "CONFLICT", exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "INTERNAL_ERROR",
                  "An unexpected error occurred. Please try again later.")
        };

        if (statusCode == 500)
            _logger.LogError(exception, "Unhandled exception for request {CorrelationId}", correlationId);

        var errorResponse = new ErrorResponse
        {
            Code = code,
            Message = message,
            RequestId = correlationId
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
    }
}