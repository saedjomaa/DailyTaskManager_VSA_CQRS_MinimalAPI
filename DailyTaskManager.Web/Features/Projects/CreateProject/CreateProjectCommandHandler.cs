using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using DailyTaskManager.Web.Infrastructure.Data;

namespace DailyTaskManager.Web.Features.Projects.CreateProject;

public sealed class CreateProjectCommandHandler(AppDbContext db, ICurrentUser currentUser, TimeProvider timeProvider)
    : ICommandHandler<CreateProjectCommand, CreateProjectResponse>
{
    public async Task<Result<CreateProjectResponse>> Handle(CreateProjectCommand command, CancellationToken cancellationToken)
    {
        // The entity sets its own Id, trims the text and picks the default color when none is given.
        var project = Project.Create(
            currentUser.Id,
            command.Name,
            command.Description,
            command.Color,
            timeProvider.GetUtcNow().UtcDateTime);

        db.Projects.Add(project);
        await db.SaveChangesAsync(cancellationToken);

        return new CreateProjectResponse(
            project.Id,
            project.Name,
            project.Description,
            project.Color,
            project.IsArchived,
            project.CreatedAtUtc);
    }
}
