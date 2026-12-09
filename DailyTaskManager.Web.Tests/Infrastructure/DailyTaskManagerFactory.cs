using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace DailyTaskManager.Web.Tests.Infrastructure;

/// <summary>
/// Starts the real web app (Program.cs) in memory, with its own empty SQLite file in the temp folder.
/// Nothing changes in the app's code: only configuration values are replaced, the same way appsettings.json works.
/// One factory = one app + one database. Each test class gets its own (IClassFixture), so classes never see each
/// other's data, while the tests inside one class share it (they create unique data, so they don't collide).
/// </summary>
public sealed class DailyTaskManagerFactory : WebApplicationFactory<Program>
{
    private readonly string _rootFolder =
        Path.Combine(Path.GetTempPath(), "DailyTaskManager.Tests", Guid.NewGuid().ToString("N"));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Directory.CreateDirectory(_rootFolder);

        // Development: applies the migrations at startup (a new, empty file gets all tables) and reads the
        // JWT signing key from appsettings.Development.json. The demo data is seeded too; tests don't rely on it.
        builder.UseEnvironment("Development");

        // UseSetting = a configuration value with the highest priority, read by Program.cs like any other.
        builder.UseSetting("ConnectionStrings:Database",
            $"Data Source={Path.Combine(_rootFolder, "tests.db")};Foreign Keys=True");
        builder.UseSetting("FileStorage:RootPath", Path.Combine(_rootFolder, "attachments"));
        builder.UseSetting("Serilog:WriteTo:1:Args:path", Path.Combine(_rootFolder, "logs", "log-.txt"));
        // Quiet test output: warnings and errors only (Development normally also prints every SQL command).
        builder.UseSetting("Serilog:MinimumLevel:Default", "Warning");
        builder.UseSetting("Serilog:MinimumLevel:Override:Microsoft.EntityFrameworkCore.Database.Command", "Warning");

        // All test requests come from the same (empty) address, and the tests register and log in many users:
        // without this the 11th login in one minute would get 429.
        builder.UseSetting("RateLimiting:AuthPermitLimit", "1000");
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();

        // SQLite keeps closed connections in a pool, which keeps the file locked. Clear it, then delete the folder.
        SqliteConnection.ClearAllPools();
        try
        {
            Directory.Delete(_rootFolder, recursive: true);
        }
        catch (IOException)
        {
            // Not important: it is in the temp folder.
        }
    }
}
