using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace PTITJS.PharmacyManagement.Infrastructure.Data
{
    public partial class PharmacyContext
    {
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<Domain.Entities.IAuditable>();
            var currentUserId = _currentUser?.UserId;

            foreach (var entry in entries)
            {
                var now = DateTime.UtcNow;

                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = now;
                    entry.Entity.CreatedById = currentUserId;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = now;
                    entry.Entity.UpdatedById = currentUserId;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

        partial void ConfigureAuditModel(ModelBuilder modelBuilder)
        {
            var auditableInterface = typeof(Domain.Entities.IAuditable);

            foreach (var entity in modelBuilder.Model.GetEntityTypes()
                .Where(t => auditableInterface.IsAssignableFrom(t.ClrType)))
            {
                var entityTypeBuilder = modelBuilder.Entity(entity.ClrType);

                entityTypeBuilder.Property<DateTime>("CreatedAt")
                    .HasColumnType("datetime2")
                    .HasComment("The date and time when the entity was created.")
                    .IsRequired();

                entityTypeBuilder.Property<DateTime?>("UpdatedAt")
                    .HasColumnType("datetime2")
                    .HasComment("The date and time when the entity was last updated.");

                entityTypeBuilder.Property<int?>("CreatedById")
                    .HasComment("The ID of the user who created the entity.");

                entityTypeBuilder.Property<int?>("UpdatedById")
                    .HasComment("The ID of the user who last updated the entity.");

                entityTypeBuilder.HasIndex("CreatedById");
                entityTypeBuilder.HasIndex("UpdatedById");
            }
        }

        partial void ConfigureBaseEntity(ModelBuilder modelBuilder)
        {
            var baseEntity = typeof(Domain.Entities.BaseEntity);

            foreach (var entity in modelBuilder.Model.GetEntityTypes()
                .Where(t => baseEntity.IsAssignableFrom(t.ClrType)))
            {
                var entityTypeBuilder = modelBuilder.Entity(entity.ClrType);

                entityTypeBuilder.Property<DateTime>("CreatedAt")
                    .HasColumnType("datetime2")
                    .HasComment("The date and time when the entity was created.")
                    .IsRequired();

                entityTypeBuilder.Property<DateTime?>("UpdatedAt")
                    .HasColumnType("datetime2")
                    .HasComment("The date and time when the entity was last updated.");

                entityTypeBuilder.Property<int?>("CreatedById")
                    .HasComment("The ID of the user who created the entity.");

                entityTypeBuilder.Property<int?>("UpdatedById")
                    .HasComment("The ID of the user who last updated the entity.");

                entityTypeBuilder.HasIndex("CreatedById");
                entityTypeBuilder.HasIndex("UpdatedById");
            }
        }
    }
}
