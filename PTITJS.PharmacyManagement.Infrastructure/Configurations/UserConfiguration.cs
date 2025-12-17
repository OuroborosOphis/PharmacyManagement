using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PTITJS.PharmacyManagement.Domain.Entities;

namespace PTITJS.PharmacyManagement.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> b)
        {
            b.ToTable("Users");
            b.HasKey(x => x.Id);

            b.HasIndex(x => x.Username).IsUnique();

            b.Property(x => x.Username).IsRequired().HasMaxLength(100);
            b.Property(x => x.PasswordHash).IsRequired().HasMaxLength(500);
            b.Property(x => x.FullName).IsRequired().HasMaxLength(200);

            b.Property(x => x.IsActive).HasDefaultValue(true);

            // Supplier extra fields
            b.Property(x => x.SupplierName).HasMaxLength(200);
            b.Property(x => x.PhoneNumber).HasMaxLength(30);
            b.Property(x => x.Email).HasMaxLength(200);

            b.Property(x => x.ReputationScore).HasDefaultValue(100);

            // Role FK
            b.HasOne(x => x.Role)
             .WithMany(r => r.Users)
             .HasForeignKey(x => x.RoleId)
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
