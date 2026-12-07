using DailyTaskManager.Web.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTaskManager.Web.Infrastructure.Data.Configurations;

internal sealed class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("Comments");
        builder.HasKey(comment => comment.Id);

        builder.Property(comment => comment.Text).IsRequired().HasMaxLength(Comment.MaximumTextLength);

        // ApplicationUser 1 ── * Comment (the author). Restrict: a user who wrote comments cannot be deleted by accident.
        // (The TaskItem 1 ── * Comment relation is configured in TaskItemConfiguration.)
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(comment => comment.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Comments are shown per task, oldest first.
        builder.HasIndex(comment => new { comment.TaskItemId, comment.CreatedAtUtc });
    }
}
