using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Tags.DeleteTag;

public sealed class DeleteTagCommandHandler(AppDbContext db, ICurrentUser currentUser)
    : ICommandHandler<DeleteTagCommand>
{
    public async Task<Result> Handle(DeleteTagCommand command, CancellationToken cancellationToken)
    {
        // Deletes the tag only. The database cascades to its TaskItemTags rows, so the tag simply
        // disappears from every task; the TASKS themselves are not touched.
        var deleted = await db.Tags
            .Where(tag => tag.Id == command.TagId && tag.OwnerId == currentUser.Id)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted == 0 ? Result.Failure(TagErrors.NotFound) : Result.Success();
    }
}
