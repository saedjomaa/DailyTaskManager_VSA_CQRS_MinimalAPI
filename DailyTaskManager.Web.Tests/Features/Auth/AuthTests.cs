using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DailyTaskManager.Web.Features.Auth.GetCurrentUser;
using DailyTaskManager.Web.Features.Auth.Login;
using DailyTaskManager.Web.Features.Auth.Register;
using DailyTaskManager.Web.Tests.Infrastructure;

namespace DailyTaskManager.Web.Tests.Features.Auth;

/// <summary>
/// Integration tests for the Auth slices: real HTTP requests through the whole pipeline
/// (rate limiter, validation decorator, handler, Identity, SQLite), checked from the outside.
/// Each test follows Arrange (prepare) → Act (one request) → Assert (check the answer).
/// </summary>
public sealed class AuthTests(DailyTaskManagerFactory factory) : IClassFixture<DailyTaskManagerFactory>
{
    private readonly CancellationToken _cancellationToken = TestContext.Current.CancellationToken;

    [Fact]
    public async Task Register_with_a_new_email_returns_201_and_the_user()
    {
        var client = factory.CreateClient();
        var email = TestUsers.NewEmail();

        var response = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterCommand("Sara Ali", email, TestUsers.Password), _cancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<RegisterResponse>(_cancellationToken);
        Assert.NotNull(user);
        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal("Sara Ali", user.FullName);
        Assert.Equal(email, user.Email);
    }

    [Fact]
    public async Task Register_with_a_taken_email_returns_409()
    {
        var client = factory.CreateClient();
        var email = TestUsers.NewEmail();
        await client.PostAsJsonAsync("/api/auth/register",
            new RegisterCommand("First", email, TestUsers.Password), _cancellationToken);

        var response = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterCommand("Second", email, TestUsers.Password), _cancellationToken);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("Auth.EmailTaken", await response.ReadErrorCodeAsync());
    }

    // [Theory] = the same test with several inputs; each [InlineData] row runs as its own test.
    [Theory]
    [InlineData("", "valid@tests.local", "Test123!")]       // no name
    [InlineData("Sara", "not-an-email", "Test123!")]        // bad email
    [InlineData("Sara", "valid@tests.local", "123")]        // weak password
    public async Task Register_with_invalid_data_returns_400(string fullName, string email, string password)
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterCommand(fullName, email, password), _cancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_with_the_right_password_returns_a_token()
    {
        var client = factory.CreateClient();
        var email = TestUsers.NewEmail();
        await client.PostAsJsonAsync("/api/auth/register",
            new RegisterCommand("Sara", email, TestUsers.Password), _cancellationToken);

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginCommand(email, TestUsers.Password), _cancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>(_cancellationToken);
        Assert.NotNull(login);
        Assert.False(string.IsNullOrWhiteSpace(login.AccessToken));
        Assert.Equal(email, login.User.Email);
        Assert.True(login.ExpiresAtUtc > DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task Login_with_a_wrong_password_returns_401()
    {
        var client = factory.CreateClient();
        var email = TestUsers.NewEmail();
        await client.PostAsJsonAsync("/api/auth/register",
            new RegisterCommand("Sara", email, TestUsers.Password), _cancellationToken);

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginCommand(email, "Wrong123!"), _cancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("Auth.InvalidCredentials", await response.ReadErrorCodeAsync());
    }

    [Fact]
    public async Task Login_with_an_unknown_email_returns_the_same_401()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginCommand(TestUsers.NewEmail(), TestUsers.Password), _cancellationToken);

        // Same code as a wrong password: an attacker can't learn which emails have an account.
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("Auth.InvalidCredentials", await response.ReadErrorCodeAsync());
    }

    [Fact]
    public async Task Me_without_a_token_returns_401()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/auth/me", _cancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_with_a_bad_token_returns_401()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "not.a.real.token");

        var response = await client.GetAsync("/api/auth/me", _cancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_with_a_token_returns_the_logged_in_user()
    {
        var client = await factory.CreateLoggedInClientAsync();

        var response = await client.GetAsync("/api/auth/me", _cancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var me = await response.Content.ReadFromJsonAsync<GetCurrentUserResponse>(_cancellationToken);
        Assert.NotNull(me);
        Assert.Equal("Test User", me.FullName);
        Assert.Equal(DateTimeKind.Utc, me.CreatedAtUtc.Kind);
    }
}
