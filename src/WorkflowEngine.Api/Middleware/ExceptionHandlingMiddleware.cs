using System.Text.Json;
using WorkflowEngine.Domain.Exceptions;

namespace WorkflowEngine.Api.Middleware;

/// <summary>Maps domain exceptions to consistent JSON HTTP error responses.</summary>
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
        catch (WorkflowException ex)
        {
            var status = ex.Reason switch
            {
                WorkflowErrorReason.Forbidden => StatusCodes.Status403Forbidden,
                WorkflowErrorReason.NotFound => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status409Conflict
            };
            await WriteError(context, status, ex.Reason.ToString(), ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await WriteError(context, StatusCodes.Status500InternalServerError, "ServerError", "An unexpected error occurred.");
        }
    }

    private static async Task WriteError(HttpContext context, int status, string code, string message)
    {
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";
        var payload = JsonSerializer.Serialize(new { code, message });
        await context.Response.WriteAsync(payload);
    }
}
