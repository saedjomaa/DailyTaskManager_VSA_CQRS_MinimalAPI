using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Infrastructure.Data;

public static class DatabaseMigrationExtensions
{
    /// <summary>
    /// Applies every migration that the database does not have yet.
    /// - No database file?   It is created, then all migrations run.
    /// - Already up to date? Nothing happens.
    /// EF Core knows which migrations ran from the "__EFMigrationsHistory" table.
    /// </summary>
    public static async Task MigrateDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        // AppDbContext is Scoped (one per HTTP request). At startup there is no request, so we create a scope ourselves.
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync(cancellationToken);
    }
}
