using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Projects.RestoreProject;

public sealed class RestoreProjectCommandHandler(AppDbContext db, ICurrentUser currentUser)
    : ICommandHandler<RestoreProjectCommand>
{
    public async Task<Result> Handle(RestoreProjectCommand command, CancellationToken cancellationToken)
    {
        var project = await db.Projects.FirstOrDefaultAsync(
            project => project.Id == command.ProjectId && project.OwnerId == currentUser.Id,
            cancellationToken);

        if (project is null)
        {
            return Result.Failure(ProjectErrors.NotFound);
        }

        project.Restore();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
