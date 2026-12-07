using DailyTaskManager.Web.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTaskManager.Web.Infrastructure.Data.Configurations;

internal sealed class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.ToTable("Tags");
        builder.HasKey(tag => tag.Id);

        builder.Property(tag => tag.Name).IsRequired().HasMaxLength(Tag.MaximumNameLength);
        builder.Property(tag => tag.Color).IsRequired().HasMaxLength(ProjectConfiguration.ColorLength);

        // ApplicationUser 1 ── * Tag. Deleting a user deletes their tags.
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(tag => tag.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        // A user cannot have two tags with the same name (another user can).
        builder.HasIndex(tag => new { tag.OwnerId, tag.Name }).IsUnique();
    }
}
