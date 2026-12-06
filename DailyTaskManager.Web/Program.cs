using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Gives every error response the standard ProblemDetails shape.
builder.Services.AddProblemDetails();

// The system clock, injected wherever the current time is needed (testable, unlike DateTime.Now).
builder.Services.AddSingleton(TimeProvider.System);

// Registers every command/query handler in this project.
builder.Services.AddCqrs(typeof(Program).Assembly);

// Registers every IEndpoint (one per slice) in this project.
builder.Services.AddEndpoints(typeof(Program).Assembly);

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

// Maps every slice's endpoint under /api.
app.MapEndpoints();

app.Run();
