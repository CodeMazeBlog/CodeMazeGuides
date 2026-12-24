using IExceptionHandlerInterface.Models;
using Microsoft.AspNetCore.Diagnostics;

namespace IExceptionHandlerInterface.Middleware;

public class BadRequestExceptionHandler(ILogger<BadRequestExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not BadHttpRequestException badRequestException)
        {
            return false;
        }

        logger.LogWarning(badRequestException, "The request is invalid");

        var errorResponse = new ErrorResponse
        {
            Title = "Invalid Request",
            StatusCode = badRequestException.StatusCode,
            Message = badRequestException.Message
        };

        httpContext.Response.StatusCode = errorResponse.StatusCode;

        await httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken);

        return true;
    }
}
