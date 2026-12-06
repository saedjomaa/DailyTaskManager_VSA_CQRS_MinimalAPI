using DailyTaskManager.Web.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTaskManager.Web.Infrastructure.Data.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(user => user.Id);

        builder.Property(user => user.Name).IsRequired().HasMaxLength(User.MaximumNameLength);
        builder.Property(user => user.Email).IsRequired().HasMaxLength(User.MaximumEmailLength);
        builder.Property(user => user.PasswordHash).IsRequired();

        // One account per email. The database itself refuses duplicates, even if two requests race.
        builder.HasIndex(user => user.Email).IsUnique();
    }
}
