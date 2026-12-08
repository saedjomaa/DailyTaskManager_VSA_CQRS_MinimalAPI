using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Tags.GetTags;

public sealed class GetTagsQueryHandler(AppDbContext db, ICurrentUser currentUser)
    : IQueryHandler<GetTagsQuery, IReadOnlyList<GetTagsResponse>>
{
    public async Task<Result<IReadOnlyList<GetTagsResponse>>> Handle(GetTagsQuery query, CancellationToken cancellationToken)
    {
        IReadOnlyList<GetTagsResponse> tags = await db.Tags
            .AsNoTracking()
            .Where(tag => tag.OwnerId == currentUser.Id)
            .OrderBy(tag => tag.Name.ToLower())
            .Select(tag => new GetTagsResponse(
                tag.Id,
                tag.Name,
                tag.Color,
                // Tag has no "Tasks" navigation (only TaskItem.Tags), so count from the task side:
                // a sub-query over the TaskItemTags join table.
                db.Tasks.Count(task => task.Tags.Any(taskTag => taskTag.Id == tag.Id))))
            .ToListAsync(cancellationToken);

        // Result.Success(...) and not the implicit conversion: C# can't convert implicitly to/from an interface.
        return Result.Success(tags);
    }
}
