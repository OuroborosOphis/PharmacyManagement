using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PTITJS.PharmacyManagement.Domain.Entities;

namespace PTITJS.PharmacyManagement.Infrastructure.Data
{
    public partial class PharmacyContext
    {
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var currentUserId = _currentUser?.UserId; // Guid?

            // 1) Set CreatedAt/UpdatedAt cho t?t c? entity k? th?a BaseEntity<Guid>
            foreach (var entry in ChangeTracker.Entries<BaseEntity<Guid>>())
            {
                if (entry.State == EntityState.Added)
                    entry.Entity.CreatedAt = now;

                if (entry.State == EntityState.Modified)
                    entry.Entity.UpdatedAt = now;
            }

            // 2) Set CreatedById/UpdatedById cho entity implement IAuditable<Guid>
            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is IAuditable<Guid> auditable)
                {
                    if (entry.State == EntityState.Added)
                        auditable.CreatedById = currentUserId;

                    if (entry.State == EntityState.Modified)
                        auditable.UpdatedById = currentUserId;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

        partial void ConfigureAuditModel(ModelBuilder modelBuilder)
        {
            var auditableInterface = typeof(IAuditable<Guid>);

            foreach (var entity in modelBuilder.Model.GetEntityTypes()
                .Where(t => auditableInterface.IsAssignableFrom(t.ClrType)))
            {
                var entityTypeBuilder = modelBuilder.Entity(entity.ClrType);

                // ?�y l� property th?t tr�n entity (kh�ng ph?i shadow) v� entity implement IAuditable<Guid>
                entityTypeBuilder.Property<Guid?>("CreatedById")
                    .HasComment("The ID of the user who created the entity.");

                entityTypeBuilder.Property<Guid?>("UpdatedById")
                    .HasComment("The ID of the user who last updated the entity.");

                entityTypeBuilder.HasIndex("CreatedById");
                entityTypeBuilder.HasIndex("UpdatedById");
            }
        }

        partial void ConfigureBaseEntity(ModelBuilder modelBuilder)
        {
            var baseEntity = typeof(BaseEntity<Guid>);

            foreach (var entity in modelBuilder.Model.GetEntityTypes()
                .Where(t => baseEntity.IsAssignableFrom(t.ClrType)))
            {
                var entityTypeBuilder = modelBuilder.Entity(entity.ClrType);

                // CreatedAt/UpdatedAt l� property th?t tr�n BaseEntity<Guid>
                entityTypeBuilder.Property<DateTime>("CreatedAt")
                    .HasColumnType("datetime2")
                    .HasComment("The date and time when the entity was created.")
                    .IsRequired();

                entityTypeBuilder.Property<DateTime?>("UpdatedAt")
                    .HasColumnType("datetime2")
                    .HasComment("The date and time when the entity was last updated.");
            }
        }
    }
}
