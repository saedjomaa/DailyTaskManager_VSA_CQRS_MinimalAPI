using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;

var builder = WebApplication.CreateBuilder(args);

// Gives every error response the standard ProblemDetails shape.
builder.Services.AddProblemDetails();

// Registers every command/query handler in this project.
builder.Services.AddCqrs(typeof(Program).Assembly);

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

// TEMPORARY demo endpoints for phase 3 (Result pattern). They will be removed in phase 6.
var demo = app.MapGroup("/api/demo/results");

demo.MapGet("/success", () =>
    Result.Success(new { Id = 1, Name = "My first project" }).ToHttpResult());

demo.MapGet("/not-found", () =>
    Result.Failure<string>(Error.NotFound("Projects.NotFound", "The project with id 42 was not found."))
        .ToHttpResult());

demo.MapGet("/conflict", () =>
    Result.Failure<string>(Error.Conflict("Projects.NameTaken", "A project with this name already exists."))
        .ToHttpResult());

demo.MapGet("/validation", () =>
    Result.Failure<string>(new ValidationError(new Dictionary<string, string[]>
    {
        ["name"] = ["Name is required."],
        ["color"] = ["Color must be a hex value like #3b82f6."]
    })).ToHttpResult());

// TEMPORARY demo endpoints for phase 5 (handlers injected directly). They will be removed in phase 6.
var handlersDemo = app.MapGroup("/api/demo/handlers");

handlersDemo.MapGet("/greet", async (
        string? name, IQueryHandler<GreetQuery, string> handler, CancellationToken ct) =>
    (await handler.Handle(new GreetQuery(name), ct)).ToHttpResult());

handlersDemo.MapPost("/add", async (
        int a, int b, ICommandHandler<AddNumbersCommand, int> handler, CancellationToken ct) =>
    (await handler.Handle(new AddNumbersCommand(a, b), ct)).ToHttpResult());

handlersDemo.MapPost("/ping", async (ICommandHandler<PingCommand> handler, CancellationToken ct) =>
    (await handler.Handle(new PingCommand(), ct)).ToHttpResult());

app.Run();

// ---------- TEMPORARY demo handlers for phase 5 (removed in phase 6) ----------

// A query: reads, returns a value.
sealed record GreetQuery(string? Name) : IQuery<string>;

sealed class GreetQueryHandler : IQueryHandler<GreetQuery, string>
{
    public Task<Result<string>> Handle(GreetQuery query, CancellationToken cancellationToken)
    {
        Result<string> result = string.IsNullOrWhiteSpace(query.Name)
            ? Error.Failure("Demo.NameMissing", "Please pass ?name=...")
            : $"Hello, {query.Name}!";
        return Task.FromResult(result);
    }
}

// A command that returns a value.
sealed record AddNumbersCommand(int A, int B) : ICommand<int>;

sealed class AddNumbersCommandHandler : ICommandHandler<AddNumbersCommand, int>
{
    public Task<Result<int>> Handle(AddNumbersCommand command, CancellationToken cancellationToken) =>
        Task.FromResult<Result<int>>(command.A + command.B);
}

// A command that returns no value.
sealed record PingCommand : ICommand;

sealed class PingCommandHandler : ICommandHandler<PingCommand>
{
    public Task<Result> Handle(PingCommand command, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());
}
