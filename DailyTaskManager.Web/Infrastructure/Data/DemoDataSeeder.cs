using DailyTaskManager.Web.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Infrastructure.Data;

/// <summary>
/// Fills an EMPTY database with demo data, so the app has something to show right after the first run.
/// Called by EF Core after migrations (UseAsyncSeeding in AddDatabase), in Development only.
///
/// Demo login (used from phase 15):  demo@dailytasks.local  /  Demo123!
/// </summary>
public static class DemoDataSeeder
{
    public const string DemoEmail = "demo@dailytasks.local";
    public const string DemoPassword = "Demo123!";

    public static async Task SeedAsync(DbContext db, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        // Runs on every start, so it must do nothing when data is already there.
        if (await db.Set<ApplicationUser>().AnyAsync(cancellationToken))
        {
            return;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        // Due dates are calendar days for the person using the app, so "today" is the LOCAL date
        // (at 02:00 in Riyadh it is already tomorrow, while UTC is still on yesterday).
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

        // The user. The Register slice uses UserManager.CreateAsync, but EF Core's seeding callback only gives
        // us the DbContext, so we fill the fields UserManager would fill ourselves:
        var demo = ApplicationUser.Create("Demo User", DemoEmail, now.AddDays(-14));
        demo.PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(demo, DemoPassword); // same hasher as Identity
        demo.NormalizedUserName = demo.UserName!.ToUpperInvariant();                     // Identity looks users up
        demo.NormalizedEmail = demo.Email!.ToUpperInvariant();                           // by these UPPERCASE copies
        demo.SecurityStamp = Guid.NewGuid().ToString("N");                               // changes when credentials change
        demo.LockoutEnabled = true;                                                      // allow lockout (phase 15)
        demo.EmailConfirmed = true;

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
}
