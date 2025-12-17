using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PTITJS.PharmacyManagement.Domain.Entities;

namespace PTITJS.PharmacyManagement.Infrastructure.Configurations
{
    public class PurchaseRequestConfiguration : IEntityTypeConfiguration<PurchaseRequest>
    {
        public void Configure(EntityTypeBuilder<PurchaseRequest> b)
        {
            b.ToTable("PurchaseRequests");
            b.HasKey(x => x.Id);

            b.Property(x => x.Status).IsRequired().HasMaxLength(30);

            b.Property(x => x.InternalNote).HasColumnType("nvarchar(max)");
            b.Property(x => x.SupplierNote).HasColumnType("nvarchar(max)");
            b.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");

            // created_by -> Users
            b.HasOne(x => x.CreatedByUser)
             .WithMany()
             .HasForeignKey(x => x.CreatedByUserId)
             .OnDelete(DeleteBehavior.Restrict);

            // product_id -> Medicines
            b.HasOne(x => x.Medicine)
             .WithMany()
             .HasForeignKey(x => x.MedicineId)
             .OnDelete(DeleteBehavior.Restrict);

         
            b.HasOne(x => x.Supplier)
             .WithMany()
             .HasForeignKey(x => x.SupplierId)
             .OnDelete(DeleteBehavior.Restrict);

           
            b.HasOne(x => x.Quotation)
             .WithMany()
             .HasForeignKey(x => x.QuotationId)
             .OnDelete(DeleteBehavior.NoAction);

            
            b.HasIndex(x => x.QuotationId).IsUnique().HasFilter("[QuotationId] IS NOT NULL");
        }
    }
}
