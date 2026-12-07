using DailyTaskManager.Web.Domain;
using DailyTaskManager.Web.Infrastructure.Data;

namespace DailyTaskManager.Web.Common.Auth;

public static class IdentityServiceCollectionExtensions
{
    /// <summary>
    /// ASP.NET Core Identity, "core" version: UserManager (create users, hash and check passwords, lockout)
    /// stored in AppDbContext. No cookies, no UI pages and no roles: the API will hand out JWTs (phase 15).
    /// </summary>
    public static IServiceCollection AddUserIdentity(this IServiceCollection services)
    {
        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                // Password rules, checked by UserManager.CreateAsync. One place for them: the Register slice
                // returns Identity's messages as validation errors on the "password" field.
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;

                // One account per email.
                options.User.RequireUniqueEmail = true;

                // After 5 wrong passwords in a row the account is locked for 5 minutes (used by Login, phase 15).
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddEntityFrameworkStores<AppDbContext>();

        return services;
    }
}
