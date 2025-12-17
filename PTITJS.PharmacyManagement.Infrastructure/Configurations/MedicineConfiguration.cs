using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PTITJS.PharmacyManagement.Domain.Entities;

namespace PTITJS.PharmacyManagement.Infrastructure.Configurations
{
    public class MedicineConfiguration : IEntityTypeConfiguration<Medicine>
    {
        public void Configure(EntityTypeBuilder<Medicine> b)
        {
            b.ToTable("Medicines");
            b.HasKey(x => x.Id);

            b.Property(x => x.Name).IsRequired().HasMaxLength(255);
            b.Property(x => x.ImageUrl).HasMaxLength(1000);

            b.Property(x => x.MinStockLevel).HasDefaultValue(0);
            b.Property(x => x.TotalStockQuantity).HasDefaultValue(0);

            // 1-1 NationalDrug <-> Medicine
            b.HasOne(m => m.NationalDrug)
             .WithOne(nd => nd.Medicine)
             .HasForeignKey<Medicine>(m => m.NationalDrugId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(m => m.NationalDrugId).IsUnique();
        }
    }
}
