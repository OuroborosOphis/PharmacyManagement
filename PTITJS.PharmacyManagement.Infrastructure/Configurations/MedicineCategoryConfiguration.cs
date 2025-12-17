using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PTITJS.PharmacyManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PTITJS.PharmacyManagement.Infrastructure.Configurations
{
    public class MedicineCategoryConfiguration : IEntityTypeConfiguration<MedicineCategory>
    {
        public void Configure(EntityTypeBuilder<MedicineCategory> b)
        {
            b.ToTable("MedicineCategories");

            // Composite key
            b.HasKey(x => new { x.MedicineId, x.CategoryId });

            b.HasOne(x => x.Medicine)
             .WithMany(m => m.MedicineCategories)
             .HasForeignKey(x => x.MedicineId)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Category)
             .WithMany(c => c.MedicineCategories)
             .HasForeignKey(x => x.CategoryId)
             .OnDelete(DeleteBehavior.Cascade);

            b.Property(x => x.IsPrimary).HasDefaultValue(false);

            
            b.HasIndex(x => new { x.MedicineId, x.IsPrimary })
             .HasFilter("[IsPrimary] = 1")
             .IsUnique();
        }
    }
}
