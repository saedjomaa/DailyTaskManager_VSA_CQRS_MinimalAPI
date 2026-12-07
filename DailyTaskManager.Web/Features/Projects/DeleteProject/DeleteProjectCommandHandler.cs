using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Projects.DeleteProject;

public sealed class DeleteProjectCommandHandler(AppDbContext db, ICurrentUser currentUser)
    : ICommandHandler<DeleteProjectCommand>
{
    public async Task<Result> Handle(DeleteProjectCommand command, CancellationToken cancellationToken)
    {
        // ExecuteDeleteAsync: ONE "DELETE FROM Projects WHERE ..." straight in the database, without
        // loading the project first. It returns how many rows were deleted.
        // The tasks go too: the foreign key Tasks.ProjectId is "ON DELETE CASCADE" (ProjectConfiguration).
        var deleted = await db.Projects
            .Where(project => project.Id == command.ProjectId && project.OwnerId == currentUser.Id)
            .ExecuteDeleteAsync(cancellationToken);

        // 0 rows: the project does not exist, is someone else's, or was already deleted.
        return deleted == 0 ? Result.Failure(ProjectErrors.NotFound) : Result.Success();
    }
}
