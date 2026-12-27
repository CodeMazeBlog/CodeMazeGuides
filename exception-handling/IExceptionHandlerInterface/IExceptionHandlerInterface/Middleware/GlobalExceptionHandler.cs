using IExceptionHandlerInterface.Models;
using Microsoft.AspNetCore.Diagnostics;

namespace IExceptionHandlerInterface.Middleware;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "An error occurred while processing the request");

        var errorResponse = exception switch
        {
            BadHttpRequestException badRequestException => new ErrorResponse
            {
                Title = "Invalid Request",
                StatusCode = badRequestException.StatusCode,
                Message = badRequestException.Message
            },
            _ => new ErrorResponse
            {
                Title = "Internal Server Error",
                StatusCode = StatusCodes.Status500InternalServerError,
                Message = "An unhandled error occurred."
            }
        };

        httpContext.Response.StatusCode = errorResponse.StatusCode;

        await httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken);

        return true;
    }
}
