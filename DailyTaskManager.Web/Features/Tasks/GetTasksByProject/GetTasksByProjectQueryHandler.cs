using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Paging;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Domain;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Tasks.GetTasksByProject;

/// <summary>Every filter adds one WHERE condition; nothing runs until ToPagedResponseAsync.</summary>
public sealed class GetTasksByProjectQueryHandler(AppDbContext db, ICurrentUser currentUser, TimeProvider timeProvider)
    : IQueryHandler<GetTasksByProjectQuery, PagedResponse<GetTasksByProjectResponse>>
{
    public async Task<Result<PagedResponse<GetTasksByProjectResponse>>> Handle(
        GetTasksByProjectQuery query,
        CancellationToken cancellationToken)
    {
        // Someone else's project (or no project) → 404. Without this check the answer would be an empty
        // list, and the client couldn't tell "no tasks yet" from "wrong project".
        var projectIsMine = await db.Projects.AnyAsync(
            project => project.Id == query.ProjectId && project.OwnerId == currentUser.Id,
            cancellationToken);

        if (!projectIsMine)
        {
            return TaskErrors.ProjectNotFound;
        }

        // "Today" for the user = the local calendar day (same as the seeder), not the UTC day.
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

        var tasks = db.Tasks
            .AsNoTracking()
            .Where(task => task.ProjectId == query.ProjectId);

        if (query.Status is not null)
        {
            tasks = tasks.Where(task => task.Status == query.Status);
        }

        if (query.Priority is not null)
        {
            tasks = tasks.Where(task => task.Priority == query.Priority);
        }

        // Many-to-many filter: "tasks that have this tag" → EXISTS on the TaskItemTags join table.
        if (query.TagId is not null)
        {
            tasks = tasks.Where(task => task.Tags.Any(tag => tag.Id == query.TagId));
        }

        // Due date range, both ends included. Tasks without a due date never match a range.
        if (query.DueFrom is not null)
        {
            tasks = tasks.Where(task => task.DueDate >= query.DueFrom);
        }

        if (query.DueTo is not null)
        {
            tasks = tasks.Where(task => task.DueDate <= query.DueTo);
        }

        // Overdue = due before today and not done (the same rule as TaskItem.IsOverdue, written for SQL).
        if (query.Overdue is true)
        {
            tasks = tasks.Where(task => task.DueDate < today && task.Status != TaskItemStatus.Done);
        }
        else if (query.Overdue is false)
        {
            tasks = tasks.Where(task => !(task.DueDate < today && task.Status != TaskItemStatus.Done));
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{query.Search.Trim()}%";
            tasks = tasks.Where(task =>
                EF.Functions.Like(task.Title, pattern) ||
                (task.Description != null && EF.Functions.Like(task.Description, pattern)));
        }

        // Sort. "DueDate == null" first in the ORDER BY puts tasks without a due date at the end
        // (false sorts before true). ThenBy(Id) keeps the order fixed for paging.
        tasks = query.Sort switch
        {
            "-dueDate" => tasks.OrderBy(task => task.DueDate == null).ThenByDescending(task => task.DueDate).ThenBy(task => task.Id),
            "priority" => tasks.OrderBy(task => task.Priority).ThenBy(task => task.Id),
            "-priority" => tasks.OrderByDescending(task => task.Priority).ThenBy(task => task.Id),
            "createdAt" => tasks.OrderBy(task => task.CreatedAtUtc).ThenBy(task => task.Id),
            "-createdAt" => tasks.OrderByDescending(task => task.CreatedAtUtc).ThenBy(task => task.Id),
            "title" => tasks.OrderBy(task => task.Title.ToLower()).ThenBy(task => task.Id),
            "-title" => tasks.OrderByDescending(task => task.Title.ToLower()).ThenBy(task => task.Id),
            _ => tasks.OrderBy(task => task.DueDate == null).ThenBy(task => task.DueDate).ThenBy(task => task.Id)
        };

        var page = await tasks
            .Select(task => new GetTasksByProjectResponse(
                task.Id,
                task.Title,
                task.Description,
                task.Status,
                task.Priority,
                task.DueDate,
                task.DueDate < today && task.Status != TaskItemStatus.Done,
                task.CreatedAtUtc,
                task.CompletedAtUtc,
                task.Tags
                    .OrderBy(tag => tag.Name)
                    .Select(tag => new GetTasksByProjectTagResponse(tag.Id, tag.Name, tag.Color))
                    .ToList(),
                task.Comments.Count,
                task.Attachments.Count))
            .ToPagedResponseAsync(
                query.Page ?? PagingExtensions.DefaultPage,
                query.PageSize ?? PagingExtensions.DefaultPageSize,
                cancellationToken);

        return page;
    }
}
