using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Projects.ArchiveProject;

/// <summary>Uses the entity's own Archive() method: the rule lives in the domain.</summary>
public sealed class ArchiveProjectCommandHandler(AppDbContext db, ICurrentUser currentUser)
    : ICommandHandler<ArchiveProjectCommand>
{
    public async Task<Result> Handle(ArchiveProjectCommand command, CancellationToken cancellationToken)
    {
        var project = await db.Projects.FirstOrDefaultAsync(
            project => project.Id == command.ProjectId && project.OwnerId == currentUser.Id,
            cancellationToken);

        if (project is null)
        {
            return Result.Failure(ProjectErrors.NotFound);
        }

        // Archiving an archived project changes nothing: EF Core sees no change and sends no UPDATE.
        project.Archive();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
