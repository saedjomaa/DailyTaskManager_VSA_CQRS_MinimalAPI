using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Infrastructure.Data;

public static class DatabaseServiceCollectionExtensions
{
    /// <summary>Registers AppDbContext with SQLite, plus a database check for /health.</summary>
    public static IServiceCollection AddDatabase(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var connectionString = BuildConnectionString(configuration, environment);

        // (serviceProvider, options): the overload that gives access to other services (here TimeProvider).
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            options
                .UseSqlite(connectionString)
                // In Development, show parameter values in EF Core's SQL logs (never in production).
                .EnableSensitiveDataLogging(environment.IsDevelopment());

            // Demo data, Development only. EF Core calls these right after applying migrations:
            // the async one from MigrateAsync() (our startup), the sync one from Migrate()/"dotnet ef database update".
            if (environment.IsDevelopment())
            {
                var timeProvider = serviceProvider.GetRequiredService<TimeProvider>();
                options
                    .UseAsyncSeeding((db, _, cancellationToken) =>
                        DemoDataSeeder.SeedAsync(db, timeProvider, cancellationToken))
                    .UseSeeding((db, _) =>
                        DemoDataSeeder.SeedAsync(db, timeProvider, CancellationToken.None).GetAwaiter().GetResult());
            }
        });

        // /health now also checks that the database can be reached.
        services.AddHealthChecks().AddDbContextCheck<AppDbContext>("database");

        return services;
    }

    /// <summary>
    /// Reads "ConnectionStrings:Database" and makes a relative file path absolute, based on the project folder.
    /// Without this, "dailytasks.db" would land in whatever folder the app was started from.
    /// </summary>
    private static string BuildConnectionString(IConfiguration configuration, IHostEnvironment environment)
    {
        var builder = new SqliteConnectionStringBuilder(
            configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("Connection string 'Database' is missing in appsettings.json."));

        if (!Path.IsPathRooted(builder.DataSource))
        {
            builder.DataSource = Path.Combine(environment.ContentRootPath, builder.DataSource);
        }

        return builder.ToString();
    }
}
