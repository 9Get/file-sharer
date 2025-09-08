using System.Net;
using System.Text.Json;
using FileSharer.Application.Common.Exceptions;

namespace FileSharer.API.Middleware;

public class ExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlerMiddleware> _logger;

    public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next.Invoke(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = context.Response;
        response.ContentType = "application/json";

        string message = exception.Message;
        var statusCode = HttpStatusCode.InternalServerError;

        switch (exception)
        {
            case UnauthorizedAccessException:
                statusCode = HttpStatusCode.Unauthorized;
                break;
            case NotFoundException:
                statusCode = HttpStatusCode.NotFound;
                break;
            case ConflictException:
                statusCode = HttpStatusCode.Conflict;
                break;
            case ValidationException:
                statusCode = HttpStatusCode.BadRequest;
                break;
        }

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "An unhandled exception has occured: {Message}", message);
        }
        else
        {
            _logger.LogWarning("A handled exception has occured: {ExceptionType} - {Message}", exception.GetType().Name, message);
        }

        response.StatusCode = (int)statusCode;
        object errorResponse = new { message = statusCode == HttpStatusCode.InternalServerError ? "An internal server error has occured." : message };

        var result = JsonSerializer.Serialize(errorResponse);
        await response.WriteAsync(result);
    }
}