using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserManagement.Domain.Entities;

namespace UserManagement.Infrastructure.Persistence.Configurations;

public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("UserProfiles");

        builder.HasKey(x => x.UserId);

        builder.Property(x => x.FullName)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(x => x.Phone)
               .HasMaxLength(20)
               .IsRequired(false);

        builder.Property(x => x.Address)
               .HasMaxLength(255)
               .IsRequired(false);

        builder.HasOne(x => x.User)
               .WithOne(x => x.UserProfile)
               .HasForeignKey<UserProfile>(x => x.UserId);
    }
}
