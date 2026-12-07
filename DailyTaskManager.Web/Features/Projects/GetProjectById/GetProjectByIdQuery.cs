using DailyTaskManager.Web.Common.Cqrs;

namespace DailyTaskManager.Web.Features.Projects.GetProjectById;

/// <summary>The request of GET /api/projects/{id}: the id from the route.</summary>
public sealed record GetProjectByIdQuery(Guid ProjectId) : IQuery<GetProjectByIdResponse>;
