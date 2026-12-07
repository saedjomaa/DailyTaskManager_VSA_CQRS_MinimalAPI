using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Projects.UpdateProject;

/// <summary>
/// A write: load the entity WITH tracking, change it, save. EF Core sends an UPDATE for the changed columns only.
/// </summary>
public sealed class UpdateProjectCommandHandler(AppDbContext db, ICurrentUser currentUser)
    : ICommandHandler<UpdateProjectCommand>
{
    public async Task<Result> Handle(UpdateProjectCommand command, CancellationToken cancellationToken)
    {
        var project = await db.Projects.FirstOrDefaultAsync(
            project => project.Id == command.ProjectId && project.OwnerId == currentUser.Id,
            cancellationToken);

        if (project is null)
        {
            return Result.Failure(ProjectErrors.NotFound);
        }

        project.Update(command.Name, command.Description, command.Color);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
