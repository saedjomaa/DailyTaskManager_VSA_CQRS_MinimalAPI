using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Projects.GetProjectById;

public sealed class GetProjectByIdQueryHandler(AppDbContext db, ICurrentUser currentUser)
    : IQueryHandler<GetProjectByIdQuery, GetProjectByIdResponse>
{
    public async Task<Result<GetProjectByIdResponse>> Handle(GetProjectByIdQuery query, CancellationToken cancellationToken)
    {
        var project = await db.Projects
            .AsNoTracking()
            // Id AND owner: another user's project is "not found" for you.
            .Where(project => project.Id == query.ProjectId && project.OwnerId == currentUser.Id)
            .Select(project => new GetProjectByIdResponse(
                project.Id,
                project.Name,
                project.Description,
                project.Color,
                project.IsArchived,
                project.CreatedAtUtc,
                project.Tasks.Count,
                project.Tasks.Count(task => task.Status == TaskItemStatus.Done)))
            .FirstOrDefaultAsync(cancellationToken);

        return project is null ? ProjectErrors.NotFound : project;
    }
}
