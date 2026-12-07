using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DailyTaskManager.Web.Common.RateLimiting;

public static class RateLimitingExtensions
{
    /// <summary>Policy for login and register: protects against password guessing from one address.</summary>
    public const string AuthPolicy = "auth";

    public const int AuthPermitLimit = 10;
    public static readonly TimeSpan AuthWindow = TimeSpan.FromMinutes(1);

    /// <summary>
    /// ASP.NET Core's built-in rate limiter (no package). Endpoints opt in with .RequireRateLimiting(AuthPolicy).
    /// Identity's lockout protects ONE account; this protects against one address trying MANY accounts.
    /// </summary>
    public static IServiceCollection AddAuthRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // Fixed window: at most AuthPermitLimit requests per AuthWindow, counted separately for each
            // IP address (the "partition"). The counter starts again at the next window.
            options.AddPolicy(AuthPolicy, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = AuthPermitLimit,
                        Window = AuthWindow,
                        QueueLimit = 0   // don't wait in a queue: refuse at once
                    }));

            // Refused requests get 429 Too Many Requests, as a ProblemDetails like every other error.
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, cancellationToken) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();
                }

                var problemDetailsService = context.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
                await problemDetailsService.WriteAsync(new ProblemDetailsContext
                {
                    HttpContext = context.HttpContext,
                    ProblemDetails = new ProblemDetails
                    {
                        Status = StatusCodes.Status429TooManyRequests,
                        Title = "Too many requests",
                        Detail = "Too many attempts. Please wait a minute and try again.",
                        Extensions = { ["code"] = "RateLimit.Exceeded" }
                    }
                });
            };
        });

        return services;
    }
}
