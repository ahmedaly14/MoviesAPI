using System.Text.Json;
using FluentValidation;
using MoviesAPI.Application.Common;

namespace MoviesAPI.API.Middleware;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (Exception ex) { await HandleExceptionAsync(context, ex); }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var traceId = context.TraceIdentifier;
        logger.LogError(exception, "Unhandled exception. TraceId: {TraceId} | Path: {Path}", traceId, context.Request.Path);

        var (statusCode, message, fieldErrors) = exception switch
        {
            ValidationException ve => (400, "One or more validation errors occurred.",
                (IEnumerable<FieldError>?)ve.Errors.Select(e => new FieldError { Field = e.PropertyName, Message = e.ErrorMessage })),
            UnauthorizedAccessException => (401, "Unauthorized.", null),
            KeyNotFoundException => (404, exception.Message, null),
            InvalidOperationException => (400, exception.Message, null),
            _ => (500, env.IsDevelopment() ? exception.Message : "An internal server error occurred.", null)
        };

        var error = new ApiError { StatusCode = statusCode, Message = message, Errors = fieldErrors, TraceId = traceId, Timestamp = DateTime.UtcNow };
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(error, JsonOptions));
    }
}
