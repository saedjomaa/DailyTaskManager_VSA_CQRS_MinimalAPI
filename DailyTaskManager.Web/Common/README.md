# Common

Small, generic building blocks that **every slice uses** but that contain **no business logic**.

Planned:
- `Cqrs/`       — `ICommand`, `IQuery`, handlers, `AddCqrs()` scanning, decorators + `Decorate()` helper
- `Diagnostics/` — `CorrelationIdMiddleware`: one id per request in logs, response header and ProblemDetails
- `Endpoints/`  — `IEndpoint` and automatic endpoint registration
- `Errors/`     — `GlobalExceptionHandler` for unexpected exceptions (→ 500 ProblemDetails)
- `Results/`    — `Result<T>` and `Error`, mapped to HTTP responses
- `Auth/`       — `AddUserIdentity()` (ASP.NET Core Identity, users only), `AddJwtAuthentication()` (`JwtOptions`, `TokenService`, JWT bearer validation), `ICurrentUser`, `Roles` and `Policies` constants, `BearerSecuritySchemeTransformer` (Scalar)
- `Paging/`     — `PagedResponse<T>` + `ToPagedResponseAsync()`: one page of a list `{ items, page, pageSize, totalCount }`
- `RateLimiting/` — `AddAuthRateLimiting()`: the `auth` policy for login/register (429)

Rule: if code mentions "Project" or "Task", it does not belong here.
