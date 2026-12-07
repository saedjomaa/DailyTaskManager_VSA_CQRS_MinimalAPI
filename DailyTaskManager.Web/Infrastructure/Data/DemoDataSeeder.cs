using DailyTaskManager.Web.Common.Auth;
using DailyTaskManager.Web.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Infrastructure.Data;

/// <summary>
/// Adds demo data so the app has something to show right after the first run.
/// Called by EF Core after migrations (UseAsyncSeeding in AddDatabase), in Development only.
/// It runs on EVERY start, so each part first checks whether it is already there (and then does nothing).
/// Each part checks for itself, so a part added later (the admin, phase 16a) is also added to an existing database.
///
/// Logins:  demo@dailytasks.local / Demo123!  (normal user, owns the demo projects)
///          admin@dailytasks.local / Admin123! (Admin role, phase 16a)
/// </summary>
public static class DemoDataSeeder
{
    public const string DemoEmail = "demo@dailytasks.local";
    public const string DemoPassword = "Demo123!";
    public const string AdminEmail = "admin@dailytasks.local";
    public const string AdminPassword = "Admin123!";

    public static async Task SeedAsync(DbContext db, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        await SeedAdminAsync(db, timeProvider, cancellationToken);
        await SeedDemoUserDataAsync(db, timeProvider, cancellationToken);
    }

    /// <summary>The "Admin" role and one admin user who has it.</summary>
    private static async Task SeedAdminAsync(DbContext db, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        var normalizedRoleName = Roles.Admin.ToUpperInvariant();
        if (await db.Set<IdentityRole<Guid>>().AnyAsync(role => role.NormalizedName == normalizedRoleName, cancellationToken))
        {
            return;
        }

        // A role is just a row in AspNetRoles. (RoleManager.CreateAsync would fill NormalizedName for us.)
        var adminRole = new IdentityRole<Guid>(Roles.Admin)
        {
            Id = Guid.CreateVersion7(),
            NormalizedName = normalizedRoleName
        };

        var admin = CreateUser("Site Admin", AdminEmail, AdminPassword, timeProvider.GetUtcNow().UtcDateTime.AddDays(-30));

        db.Add(adminRole);
        db.Add(admin);

        // "admin has the Admin role" = one row in the join table AspNetUserRoles (UserId, RoleId).
        // (UserManager.AddToRoleAsync would add it for us.)
        db.Add(new IdentityUserRole<Guid> { UserId = admin.Id, RoleId = adminRole.Id });

        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>The demo user with projects, tags, tasks and comments.</summary>
    private static async Task SeedDemoUserDataAsync(DbContext db, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        var normalizedDemoEmail = DemoEmail.ToUpperInvariant();
        if (await db.Set<ApplicationUser>().AnyAsync(user => user.NormalizedEmail == normalizedDemoEmail, cancellationToken))
        {
            return;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        // Due dates are calendar days for the person using the app, so "today" is the LOCAL date
        // (at 02:00 in Riyadh it is already tomorrow, while UTC is still on yesterday).
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

        var demo = CreateUser("Demo User", DemoEmail, DemoPassword, now.AddDays(-14));

        // Tags.
        var urgent = Tag.Create(demo.Id, "urgent", "#ef4444");
        var frontend = Tag.Create(demo.Id, "frontend", "#22c55e");
        var backend = Tag.Create(demo.Id, "backend", "#8b5cf6");

        // Projects: two active, one archived.
        var website = Project.Create(demo.Id, "Website redesign", "New look for the company website.", "#3b82f6", now.AddDays(-14));
        var api = Project.Create(demo.Id, "Mobile API", "Backend for the mobile app.", "#f59e0b", now.AddDays(-10));
        var oldProject = Project.Create(demo.Id, "Old intranet", "Replaced by the new website.", "#64748b", now.AddDays(-30));
        oldProject.Archive();

        // Tasks, with due dates relative to TODAY, so the demo always has overdue / today / upcoming tasks.
        var homeLayout = TaskItem.Create(website.Id, "Design the home page layout", "Hero, features and footer.",
            TaskPriority.High, today.AddDays(-2), now.AddDays(-12));                            // overdue
        homeLayout.ChangeStatus(TaskItemStatus.InProgress, now.AddDays(-5));
        homeLayout.SetTags([urgent, frontend]);

        var colors = TaskItem.Create(website.Id, "Choose the color palette", null,
            TaskPriority.Medium, today.AddDays(-6), now.AddDays(-12));
        colors.ChangeStatus(TaskItemStatus.Done, now.AddDays(-7));                             // done
        colors.SetTags([frontend]);

        var contactForm = TaskItem.Create(website.Id, "Build the contact form", "Name, email, message; send by email.",
            TaskPriority.Medium, today, now.AddDays(-3));                                      // due today
        contactForm.SetTags([frontend, backend]);

        var seo = TaskItem.Create(website.Id, "Check SEO basics", null,
            TaskPriority.Low, null, now.AddDays(-2));                                          // no due date

        var login = TaskItem.Create(api.Id, "Add login endpoint", "Return a JWT on success.",
            TaskPriority.High, today.AddDays(1), now.AddDays(-8));                             // due tomorrow
        login.ChangeStatus(TaskItemStatus.InProgress, now.AddDays(-1));
        login.SetTags([backend, urgent]);

        var pushNotifications = TaskItem.Create(api.Id, "Send push notifications", null,
            TaskPriority.Low, today.AddDays(7), now.AddDays(-8));                              // next week
        pushNotifications.SetTags([backend]);

        // Comments.
        var comments = new[]
        {
            Comment.Create(homeLayout.Id, demo.Id, "First draft is ready for review.", now.AddDays(-4)),
            Comment.Create(homeLayout.Id, demo.Id, "Make the hero image smaller on mobile.", now.AddDays(-1)),
            Comment.Create(login.Id, demo.Id, "Use 60 minutes for the token lifetime.", now.AddHours(-5))
        };

        // No attachments: an attachment needs a real file on disk (phase 26).

        db.AddRange(demo, urgent, frontend, backend, website, api, oldProject);
        db.AddRange(homeLayout, colors, contactForm, seo, login, pushNotifications);
        db.AddRange(comments);

        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// A user ready to log in. The Register slice uses UserManager.CreateAsync, but EF Core's seeding callback only
    /// gives us the DbContext, so we fill the fields UserManager would fill ourselves.
    /// </summary>
    private static ApplicationUser CreateUser(string fullName, string email, string password, DateTime createdAtUtc)
    {
        var user = ApplicationUser.Create(fullName, email, createdAtUtc);
        user.PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(user, password); // same hasher as Identity
        user.NormalizedUserName = user.UserName!.ToUpperInvariant();                     // Identity looks users up
        user.NormalizedEmail = user.Email!.ToUpperInvariant();                           // by these UPPERCASE copies
        user.SecurityStamp = Guid.NewGuid().ToString("N");                               // changes when credentials change
        user.LockoutEnabled = true;                                                      // allow lockout (phase 15)
        user.EmailConfirmed = true;
        return user;
    }
}
