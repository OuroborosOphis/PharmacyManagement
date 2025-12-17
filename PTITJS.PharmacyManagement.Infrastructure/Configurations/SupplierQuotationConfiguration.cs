using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PTITJS.PharmacyManagement.Domain.Entities;

namespace PTITJS.PharmacyManagement.Infrastructure.Configurations
{
    public class SupplierQuotationConfiguration : IEntityTypeConfiguration<SupplierQuotation>
    {
            public void Configure(EntityTypeBuilder<SupplierQuotation> b)
            {
                b.ToTable("SupplierQuotations");
                b.HasKey(x => x.Id);

                b.Property(x => x.OfferedPrice).HasColumnType("decimal(18,2)").IsRequired();
                b.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);

                b.Property(x => x.RejectReason).HasColumnType("nvarchar(max)");
                b.Property(x => x.Evidence).HasMaxLength(500);
                b.Property(x => x.Sdk).HasMaxLength(100);


                b.HasOne(x => x.Request)
                 .WithMany(r => r.SupplierQuotations)
                 .HasForeignKey(x => x.RequestId)
                 .OnDelete(DeleteBehavior.NoAction);

                // supplier_id -> Users
                b.HasOne(x => x.Supplier)
                 .WithMany()
                 .HasForeignKey(x => x.SupplierId)
                 .OnDelete(DeleteBehavior.Restrict);


                b.HasIndex(x => new { x.RequestId, x.SupplierId }).IsUnique();
            }
        }
}
