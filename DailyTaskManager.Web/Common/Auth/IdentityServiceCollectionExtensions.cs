using DailyTaskManager.Web.Domain;
using DailyTaskManager.Web.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;

namespace DailyTaskManager.Web.Common.Auth;

public static class IdentityServiceCollectionExtensions
{
    /// <summary>
    /// ASP.NET Core Identity, "core" version: UserManager (create users, hash and check passwords, lockout)
    /// and RoleManager, stored in AppDbContext. No cookies and no UI pages: the API hands out JWTs.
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
            // Roles (only "Admin" for now, see Roles.cs): adds RoleManager and lets UserManager
            // answer GetRolesAsync / IsInRoleAsync / AddToRoleAsync.
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>();

        return services;
    }
}
