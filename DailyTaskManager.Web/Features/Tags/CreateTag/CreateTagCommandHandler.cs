using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Tags.CreateTag;

public sealed class CreateTagCommandHandler(AppDbContext db, ICurrentUser currentUser)
    : ICommandHandler<CreateTagCommand, CreateTagResponse>
{
    public async Task<Result<CreateTagResponse>> Handle(CreateTagCommand command, CancellationToken cancellationToken)
    {
        var tag = Tag.Create(currentUser.Id, command.Name, command.Color);

        // "Urgent" and "urgent" are the same tag for a person. The unique index (OwnerId, Name) in the
        // database compares exactly (SQLite), so we check without case here first, for a clear 409.
        var nameLower = tag.Name.ToLower();
        var nameTaken = await db.Tags.AnyAsync(
            existing => existing.OwnerId == currentUser.Id && existing.Name.ToLower() == nameLower,
            cancellationToken);

        if (nameTaken)
        {
            return TagErrors.NameTaken;
        }

        db.Tags.Add(tag);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // Two requests with the same name at the same moment: both passed the check above,
            // the unique index lets only one in. Same idea as Register.
            return TagErrors.NameTaken;
        }

        return new CreateTagResponse(tag.Id, tag.Name, tag.Color);
    }
}
