namespace DailyTaskManager.Web.Common.Results;

/// <summary>
/// Turns a <see cref="Result"/> into an HTTP response.
/// Success → the response you choose (200 OK by default).
/// Failure → a ProblemDetails response (RFC 9457) with the right status code.
/// </summary>
public static class ResultExtensions
{
    /// <summary>Success → 204 No Content.</summary>
    public static IResult ToHttpResult(this Result result) =>
        result.IsSuccess ? TypedResults.NoContent() : result.Error.ToProblem();

    /// <summary>Success → 200 OK with the value, or the response built by <paramref name="onSuccess"/>.</summary>
    public static IResult ToHttpResult<TValue>(this Result<TValue> result, Func<TValue, IResult>? onSuccess = null)
    {
        if (result.IsFailure)
        {
            return result.Error.ToProblem();
        }

        return onSuccess is null ? TypedResults.Ok(result.Value) : onSuccess(result.Value);
    }

    private static IResult ToProblem(this Error error)
    {
        // Validation errors get the special shape with an "errors" dictionary per field.
        if (error is ValidationError validationError)
        {
            return TypedResults.ValidationProblem(
                validationError.Errors,
                detail: error.Description,
                extensions: new Dictionary<string, object?> { ["code"] = error.Code });
        }

        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };

        return TypedResults.Problem(
            statusCode: statusCode,
            detail: error.Description,
            extensions: new Dictionary<string, object?> { ["code"] = error.Code });
    }
}
