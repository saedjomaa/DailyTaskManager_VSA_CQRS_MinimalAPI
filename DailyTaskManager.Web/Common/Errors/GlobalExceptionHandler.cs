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
        // The request could not even be READ: "?status=Blocked" is not a TaskItemStatus, or the JSON body is
        // broken / has "priority": "Urgent". Minimal APIs throw BadHttpRequestException for this (in Development;
        // in Production they answer 400 without a body). It is the client's mistake, not a bug → 400, not 500.
        if (exception is BadHttpRequestException badRequest)
        {
            logger.LogWarning("Bad request for {Method} {Path}: {Reason}",
                httpContext.Request.Method, httpContext.Request.Path, badRequest.Message);

            httpContext.Response.StatusCode = badRequest.StatusCode;
            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = new ProblemDetails
                {
                    Status = badRequest.StatusCode,
                    Title = "Bad request",
                    // e.g. 'Failed to bind parameter "Nullable<TaskItemStatus> Status" from "Blocked".'
                    Detail = badRequest.Message
                }
            });
        }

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
