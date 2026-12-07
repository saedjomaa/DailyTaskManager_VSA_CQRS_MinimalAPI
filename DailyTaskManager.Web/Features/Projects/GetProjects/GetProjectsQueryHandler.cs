using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Common.Cqrs;
using DailyTaskManager.Web.Common.Paging;
using DailyTaskManager.Web.Common.Results;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Features.Projects.GetProjects;

/// <summary>The query is built step by step; nothing runs until ToPagedResponseAsync.</summary>
public sealed class GetProjectsQueryHandler(AppDbContext db, ICurrentUser currentUser)
    : IQueryHandler<GetProjectsQuery, PagedResponse<GetProjectsResponse>>
{
    public async Task<Result<PagedResponse<GetProjectsResponse>>> Handle(
        GetProjectsQuery query,
        CancellationToken cancellationToken)
    {
        // Always start from "my projects only". Other users' projects are never in the query.
        var projects = db.Projects
            .AsNoTracking()
            .Where(project => project.OwnerId == currentUser.Id);

        // Archived projects are hidden unless asked for.
        if (query.IncludeArchived is not true)
        {
            projects = projects.Where(project => !project.IsArchived);
        }

        // Search in the name and the description. LIKE '%web%' in SQL; SQLite's LIKE ignores
        // the case of English letters, so "WEB" finds "Website".
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{query.Search.Trim()}%";
            projects = projects.Where(project =>
                EF.Functions.Like(project.Name, pattern) ||
                (project.Description != null && EF.Functions.Like(project.Description, pattern)));
        }

        // Sort. Default: newest first. ThenBy(Id) makes the order fixed even when two rows are equal,
        // so paging never shows a row twice or skips one.
        projects = query.Sort switch
        {
            "name" => projects.OrderBy(project => project.Name.ToLower()).ThenBy(project => project.Id),
            "-name" => projects.OrderByDescending(project => project.Name.ToLower()).ThenBy(project => project.Id),
            "createdAt" => projects.OrderBy(project => project.CreatedAtUtc).ThenBy(project => project.Id),
            _ => projects.OrderByDescending(project => project.CreatedAtUtc).ThenBy(project => project.Id)
        };

        var page = await projects
            .Select(project => new GetProjectsResponse(
                project.Id,
                project.Name,
                project.Description,
                project.Color,
                project.IsArchived,
                project.CreatedAtUtc,
                project.Tasks.Count))
            .ToPagedResponseAsync(
                query.Page ?? PagingExtensions.DefaultPage,
                query.PageSize ?? PagingExtensions.DefaultPageSize,
                cancellationToken);

        return page;
    }
}
