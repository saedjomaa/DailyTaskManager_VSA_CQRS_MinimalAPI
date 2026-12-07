namespace DailyTaskManager.Web.Features.Projects.UpdateProject;

/// <summary>What the client sends in the JSON body of PUT /api/projects/{id} (no id: the id is in the URL).</summary>
public sealed record UpdateProjectRequest(string Name, string? Description, string? Color);
