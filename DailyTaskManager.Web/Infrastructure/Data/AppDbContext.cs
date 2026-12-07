using DailyTaskManager.Web.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DailyTaskManager.Web.Infrastructure.Data;

/// <summary>
/// The only data-access type. Handlers use it directly (no repositories): each slice writes the query it needs.
/// One DbSet = one table.
///
/// Inherits from Identity's <see cref="IdentityUserContext{TUser, TKey}"/>: users only, NO roles. It adds the
/// Users DbSet and Identity's user tables with their default names (AspNetUsers, AspNetUserClaims,
/// AspNetUserLogins, AspNetUserTokens). Identity's UserManager reads and writes users through this same context.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityUserContext<ApplicationUser, Guid>(options)
{
    // "Users" comes from the base class.
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Attachment> Attachments => Set<Attachment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // FIRST: Identity configures its tables (AspNetUsers, AspNetUserClaims, ...), keys and indexes.
        // Our configurations below can then add to them.
        base.OnModelCreating(modelBuilder);

        // Loads every IEntityTypeConfiguration<T> class in this project (the Configurations folder).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
