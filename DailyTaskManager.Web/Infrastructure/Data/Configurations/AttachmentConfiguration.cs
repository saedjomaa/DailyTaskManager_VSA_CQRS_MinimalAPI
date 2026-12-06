using DailyTaskManager.Web.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTaskManager.Web.Infrastructure.Data.Configurations;

internal sealed class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.ToTable("Attachments");
        builder.HasKey(attachment => attachment.Id);

        builder.Property(attachment => attachment.FileName).IsRequired().HasMaxLength(Attachment.MaximumFileNameLength);
        builder.Property(attachment => attachment.ContentType).IsRequired().HasMaxLength(100);

        // A Guid in "N" format: 32 characters, no dashes. Unique: two files never share a name on disk.
        builder.Property(attachment => attachment.StoredFileName).IsRequired().HasMaxLength(32);
        builder.HasIndex(attachment => attachment.StoredFileName).IsUnique();

        // (The TaskItem 1 ── * Attachment relation is configured in TaskItemConfiguration.)
    }
}
