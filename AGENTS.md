# AGENTS.md — Instructions for AI coding agents

This file tells any AI assistant (Claude, Copilot, Codex, Cursor, ...) how to work on this project.
Read it before changing anything. Also read [REQUIREMENTS.md](REQUIREMENTS.md), [ARCHITECTURE.md](ARCHITECTURE.md)
and [PLAN.md](PLAN.md).

## About the user
- The user is **learning** .NET (VSA, CQRS, Minimal API) and Vue while building this project.
- The user speaks **Arabic**. Explain concepts in Arabic unless they write in another language.

## How to work
1. **One phase at a time.** Follow [PLAN.md](PLAN.md) in order. Finish one phase, then **stop** and wait for the
   user to say "continue". Never do several phases in one go.
2. **Each phase:** explain *what* and *why* → write a small amount of code → build and run to verify →
   summarize what was learned and which files to open.
3. **Tick the phase** in PLAN.md when it is done.
4. **Never add anything the user did not choose.** If the user skips a question or is unsure, recommend an option
   and let them decide. Optional concepts in PLAN.md are applied only after the user says yes.
5. **Ask before** changing the plan, adding packages that aren't listed, or restructuring folders.
6. If the solution is open in Visual Studio, warn the user before moving or renaming files.

## Project rules
- **Structure:** flat solution. No `src/`, `tests/`, `backend/` or `frontend/` folders.
- **Frontend inside the web project:** Vue lives in `DailyTaskManager.Web/ClientApp`. Never create a separate
  frontend project outside it (workplace rule).
- **Vertical slices:** one use case = one file in `Features/<Area>/`, holding command/query, validator, handler,
  response and endpoint. Slices never call each other.
- **CQRS:** use `ICommand`/`IQuery` and their handlers in `Common/Cqrs`. Endpoints get the handler **injected
  directly** (e.g. `ICommandHandler<CreateProject.Command, Guid> handler`). **No dispatcher, no MediatR.**
- **Decorators:** applied with our own `Decorate()` helper in `Common/Cqrs`. **Do not add Scrutor.**
- **Errors:** return `Result<T>` for expected failures; don't throw exceptions for them.
- **Logging:** inject `ILogger<T>` as usual; Serilog (configured in `appsettings.json`) writes to the console and
  `logs/`. Change sinks/levels in configuration, not in code.
- **Users:** ASP.NET Core Identity core only. Create users and check passwords through `UserManager<ApplicationUser>`;
  never hash or compare passwords by hand. No roles, no Identity UI, no `MapIdentityApi`.
- **Secrets:** never put a real secret (e.g. `Jwt:SigningKey`) in `appsettings.json`. Development's key lives in
  `appsettings.Development.json`; other environments use environment variables (`Jwt__SigningKey`).
- **Auth endpoints** (login, register) use `.RequireRateLimiting(RateLimitingExtensions.AuthPolicy)`.
- **Protected by default:** every `/api` endpoint requires a login; only public ones add `.AllowAnonymous()`.
  Handlers get the user from `ICurrentUser`, never from the request.
- **Admin endpoints** live in `Features/Admin/`, use routes `admin/...` and add
  `.RequireAuthorization(Policies.AdminOnly)`. Use the `Roles`/`Policies` constants, never role strings.
- **Database:** SQLite + EF Core. Queries use `AsNoTracking()` and project to DTOs.
- **Endpoints:** each slice has a nested `Endpoint : IEndpoint` class (own code, **no Carter**). Routes are written
  without `/api` (`MapEndpoints()` adds it); every endpoint documents itself with `.WithSummary()`,
  `.Produces<T>()` and `.ProducesValidationProblem()` / `.ProducesProblem()` for Scalar; endpoints only call their injected handler and turn the `Result` into an HTTP response.
- **Frontend:** Vue 3.5 Composition API with `<script setup lang="ts">`, Pinia, Vue Router, vue-i18n.
  Use CSS logical properties so RTL works.

## Commands
Run from the solution root (`VUE_VSA_CQRS_MinimalAPI`):

```powershell
dotnet build DailyTaskManager.slnx
dotnet run --project DailyTaskManager.Web
dotnet test

# EF Core migrations (local tool; run "dotnet tool restore" once after cloning)
dotnet ef migrations add <Name> --project DailyTaskManager.Web --output-dir Infrastructure/Data/Migrations
dotnet ef migrations list --project DailyTaskManager.Web
```

Frontend (from `DailyTaskManager.Web/ClientApp`, after phase 30):

```powershell
npm run type-check
npm run lint
npm run build
```

## Environment
- Windows 11, PowerShell
- .NET SDK 11.0.100 · Node.js v24.18.0 · npm 11.16.0
- API URL in development: `http://localhost:5200` · Vite: `http://localhost:5173`
