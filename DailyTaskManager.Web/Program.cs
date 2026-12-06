using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;
using DailyTaskManager.Web.Common.Errors;

var builder = WebApplication.CreateBuilder(args);

// Gives every error response the standard ProblemDetails shape.
builder.Services.AddProblemDetails();

// Turns unexpected exceptions into a logged, safe 500 ProblemDetails.
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// The system clock, injected wherever the current time is needed (testable, unlike DateTime.Now).
builder.Services.AddSingleton(TimeProvider.System);

// Registers every command/query handler and validator, wrapped by the logging and validation decorators.
builder.Services.AddCqrs(typeof(Program).Assembly);

// Registers every IEndpoint (one per slice) in this project.
builder.Services.AddEndpoints(typeof(Program).Assembly);

var app = builder.Build();

// First in the pipeline, so it catches exceptions thrown by everything after it.
app.UseExceptionHandler();

app.MapGet("/", () => "Hello World!");

// Maps every slice's endpoint under /api.
app.MapEndpoints();

app.Run();
