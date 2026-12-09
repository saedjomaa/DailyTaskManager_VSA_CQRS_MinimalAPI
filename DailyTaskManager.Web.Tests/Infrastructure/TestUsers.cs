using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DailyTaskManager.Web.Features.Auth.Login;
using DailyTaskManager.Web.Features.Auth.Register;

namespace DailyTaskManager.Web.Tests.Infrastructure;

/// <summary>Helpers that every test class uses: new users, logged-in clients and reading ProblemDetails.</summary>
public static class TestUsers
{
    public const string Password = "Test123!";

    /// <summary>A new, unique email for each call, so tests never depend on each other's users.</summary>
    public static string NewEmail() => $"user-{Guid.NewGuid():N}@tests.local";

    /// <summary>Registers a new user, logs in, and returns an HttpClient that sends its token on every request.</summary>
    public static async Task<HttpClient> CreateLoggedInClientAsync(this DailyTaskManagerFactory factory)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var client = factory.CreateClient();
        var email = NewEmail();

        var register = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterCommand("Test User", email, Password), cancellationToken);
        register.EnsureSuccessStatusCode();

        var login = await client.PostAsJsonAsync("/api/auth/login",
            new LoginCommand(email, Password), cancellationToken);
        login.EnsureSuccessStatusCode();
        var token = await login.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.AccessToken);
        return client;
    }

    /// <summary>Reads the "code" of a ProblemDetails error body, e.g. "Auth.EmailTaken".</summary>
    public static async Task<string?> ReadErrorCodeAsync(this HttpResponseMessage response)
    {
        using var body = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken),
            cancellationToken: TestContext.Current.CancellationToken);

        return body.RootElement.TryGetProperty("code", out var code) ? code.GetString() : null;
    }
}
