using DailyTaskManager.Web.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTaskManager.Web.Infrastructure.Data.Configurations;

/// <summary>
/// Only OUR additions to the user. Identity already configures its own columns (UserName, Email,
/// PasswordHash, ...) and indexes, including a UNIQUE index on NormalizedUserName. Because UserName is the
/// email, that index also stops two accounts with the same email, even if two requests race.
/// </summary>
internal sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        // The table keeps Identity's default name, "AspNetUsers".
        builder.Property(user => user.FullName).IsRequired().HasMaxLength(ApplicationUser.MaximumFullNameLength);
    }
}
