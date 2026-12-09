using System.Net;
using System.Net.Http.Json;
using DailyTaskManager.Web.Common.Paging;
using DailyTaskManager.Web.Features.Projects.CreateProject;
using DailyTaskManager.Web.Features.Projects.GetProjectById;
using DailyTaskManager.Web.Features.Projects.GetProjects;
using DailyTaskManager.Web.Features.Projects.UpdateProject;
using DailyTaskManager.Web.Tests.Infrastructure;
using Microsoft.AspNetCore.Http;

namespace DailyTaskManager.Web.Tests.Features.Projects;

/// <summary>
/// Integration tests for the Projects slices. Every test logs in as a NEW user, so it starts with
/// zero projects and the counts and orders it checks are exact, even though the tests share one database.
/// </summary>
public sealed class ProjectsTests(DailyTaskManagerFactory factory) : IClassFixture<DailyTaskManagerFactory>
{
    private readonly CancellationToken _cancellationToken = TestContext.Current.CancellationToken;

    [Fact]
    public async Task Projects_without_a_token_returns_401()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/projects", _cancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Create_returns_201_with_a_location_that_can_be_read()
    {
        var client = await factory.CreateLoggedInClientAsync();

        var response = await client.PostAsJsonAsync("/api/projects",
            new CreateProjectCommand("  Website  ", "New company site", "#3b82f6"), _cancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<CreateProjectResponse>(_cancellationToken);
        Assert.NotNull(created);
        Assert.Equal("Website", created.Name);   // trimmed by the entity
        Assert.Equal($"/api/projects/{created.Id}", response.Headers.Location?.ToString());

        // The Location header really points to the new project.
        var project = await client.GetFromJsonAsync<GetProjectByIdResponse>(
            response.Headers.Location, _cancellationToken);
        Assert.NotNull(project);
        Assert.Equal("Website", project.Name);
        Assert.Equal("New company site", project.Description);
        Assert.Equal("#3b82f6", project.Color);
        Assert.False(project.IsArchived);
        Assert.Equal(0, project.TaskCount);
    }

    [Theory]
    [InlineData("", null)]           // name is required
    [InlineData("Website", "blue")]  // color must be like #3b82f6
    public async Task Create_with_invalid_data_returns_400_with_the_field_errors(string name, string? color)
    {
        var client = await factory.CreateLoggedInClientAsync();

        var response = await client.PostAsJsonAsync("/api/projects",
            new CreateProjectCommand(name, null, color), _cancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(_cancellationToken);
        Assert.NotNull(problem);
        Assert.NotEmpty(problem.Errors);
    }

    [Fact]
    public async Task Another_users_project_is_404_not_403()
    {
        var owner = await factory.CreateLoggedInClientAsync();
        var stranger = await factory.CreateLoggedInClientAsync();
        var project = await CreateProjectAsync(owner, "Secret plans");

        var read = await stranger.GetAsync($"/api/projects/{project.Id}", _cancellationToken);
        var update = await stranger.PutAsJsonAsync($"/api/projects/{project.Id}",
            new UpdateProjectRequest("Hacked", null, null), _cancellationToken);
        var delete = await stranger.DeleteAsync($"/api/projects/{project.Id}", _cancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
        Assert.Equal("Projects.NotFound", await read.ReadErrorCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);

        // And the owner's project is untouched.
        var mine = await owner.GetFromJsonAsync<GetProjectByIdResponse>(
            $"/api/projects/{project.Id}", _cancellationToken);
        Assert.Equal("Secret plans", mine!.Name);
    }

    [Fact]
    public async Task List_shows_only_my_projects()
    {
        var me = await factory.CreateLoggedInClientAsync();
        var someoneElse = await factory.CreateLoggedInClientAsync();
        await CreateProjectAsync(me, "Mine");
        await CreateProjectAsync(someoneElse, "Not mine");

        var page = await GetProjectsAsync(me, "");

        Assert.Equal(1, page.TotalCount);
        Assert.Equal("Mine", Assert.Single(page.Items).Name);
    }

    [Fact]
    public async Task List_supports_search_sort_and_paging()
    {
        var client = await factory.CreateLoggedInClientAsync();
        foreach (var name in new[] { "Cherry web", "apple web", "Banana app", "Date web" })
        {
            await CreateProjectAsync(client, name);
        }

        // search: "WEB" matches 3 projects, whatever the case.
        var search = await GetProjectsAsync(client, "?search=WEB&sort=name");
        Assert.Equal(3, search.TotalCount);
        Assert.Equal(["apple web", "Cherry web", "Date web"], search.Items.Select(project => project.Name));

        // paging: page 2 of size 3 holds the 4th project by name; TotalCount still counts all 4.
        var page2 = await GetProjectsAsync(client, "?sort=name&page=2&pageSize=3");
        Assert.Equal(4, page2.TotalCount);
        Assert.Equal(2, page2.Page);
        Assert.Equal("Date web", Assert.Single(page2.Items).Name);

        // sort descending.
        var descending = await GetProjectsAsync(client, "?sort=-name");
        Assert.Equal("Date web", descending.Items[0].Name);
    }

    [Theory]
    [InlineData("?sort=color")]
    [InlineData("?page=0")]
    [InlineData("?pageSize=51")]
    public async Task List_with_invalid_paging_or_sort_returns_400(string queryString)
    {
        var client = await factory.CreateLoggedInClientAsync();

        var response = await client.GetAsync($"/api/projects{queryString}", _cancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_changes_the_project()
    {
        var client = await factory.CreateLoggedInClientAsync();
        var project = await CreateProjectAsync(client, "Old name");

        var response = await client.PutAsJsonAsync($"/api/projects/{project.Id}",
            new UpdateProjectRequest("New name", "Now with a description", "#10b981"), _cancellationToken);

        Assert.True(response.IsSuccessStatusCode, $"Expected success, got {(int)response.StatusCode}.");
        var updated = await client.GetFromJsonAsync<GetProjectByIdResponse>(
            $"/api/projects/{project.Id}", _cancellationToken);
        Assert.Equal("New name", updated!.Name);
        Assert.Equal("Now with a description", updated.Description);
        Assert.Equal("#10b981", updated.Color);
    }

    [Fact]
    public async Task Archived_projects_are_hidden_until_asked_for_and_can_be_restored()
    {
        var client = await factory.CreateLoggedInClientAsync();
        var project = await CreateProjectAsync(client, "Old work");

        var archive = await client.PostAsync($"/api/projects/{project.Id}/archive", null, _cancellationToken);
        Assert.True(archive.IsSuccessStatusCode);

        Assert.Equal(0, (await GetProjectsAsync(client, "")).TotalCount);
        var withArchived = await GetProjectsAsync(client, "?includeArchived=true");
        Assert.True(Assert.Single(withArchived.Items).IsArchived);

        var restore = await client.PostAsync($"/api/projects/{project.Id}/restore", null, _cancellationToken);
        Assert.True(restore.IsSuccessStatusCode);
        Assert.Equal(1, (await GetProjectsAsync(client, "")).TotalCount);
    }

    [Fact]
    public async Task Delete_removes_the_project()
    {
        var client = await factory.CreateLoggedInClientAsync();
        var project = await CreateProjectAsync(client, "Short-lived");

        var delete = await client.DeleteAsync($"/api/projects/{project.Id}", _cancellationToken);
        var read = await client.GetAsync($"/api/projects/{project.Id}", _cancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
    }

    private async Task<CreateProjectResponse> CreateProjectAsync(HttpClient client, string name)
    {
        var response = await client.PostAsJsonAsync("/api/projects",
            new CreateProjectCommand(name, null, null), _cancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CreateProjectResponse>(_cancellationToken))!;
    }

    private async Task<PagedResponse<GetProjectsResponse>> GetProjectsAsync(HttpClient client, string queryString) =>
        (await client.GetFromJsonAsync<PagedResponse<GetProjectsResponse>>(
            $"/api/projects{queryString}", _cancellationToken))!;
}
