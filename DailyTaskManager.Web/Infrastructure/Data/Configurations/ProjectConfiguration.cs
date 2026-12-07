using DailyTaskManager.Web.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTaskManager.Web.Infrastructure.Data.Configurations;

internal sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");
        builder.HasKey(project => project.Id);

        builder.Property(project => project.Name).IsRequired().HasMaxLength(Project.MaximumNameLength);
        builder.Property(project => project.Description).HasMaxLength(Project.MaximumDescriptionLength);
        builder.Property(project => project.Color).IsRequired().HasMaxLength(ColorLength);

        // ApplicationUser 1 ── * Project. Project has no "Owner" navigation, only the OwnerId foreign key.
        // Cascade: deleting a user deletes their projects.
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(project => project.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        // Project 1 ── * TaskItem, through the Project.Tasks navigation (backed by the private _tasks field).
        // Cascade: deleting a project deletes its tasks.
        builder.HasMany(project => project.Tasks)
            .WithOne()
            .HasForeignKey(task => task.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    /// <summary>"#rrggbb"</summary>
    internal const int ColorLength = 7;
}
