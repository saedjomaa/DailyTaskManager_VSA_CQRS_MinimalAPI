using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DailyTaskManager.Web.Common.Errors;

/// <summary>
/// Catches every UNEXPECTED exception (a bug, the database is down, ...) that escapes an endpoint.
/// It logs the full exception for developers and returns a safe 500 ProblemDetails to the client,
/// without leaking internal details such as the stack trace.
///
/// Expected failures (validation, not found, ...) never get here: they are returned as Result, not thrown.
/// </summary>
internal sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception for {Method} {Path}",
            httpContext.Request.Method, httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        // Writes the standard ProblemDetails JSON (a traceId is added automatically).
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Server error",
                Detail = "An unexpected error occurred. Please try again later."
            }
        });
    }
}
