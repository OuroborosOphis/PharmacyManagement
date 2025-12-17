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
    public class BatchConfiguration : IEntityTypeConfiguration<Batch>
    {
        public void Configure(EntityTypeBuilder<Batch> b)
        {
            b.ToTable("Batches");
            b.HasKey(x => x.Id);

            b.HasOne(x => x.Medicine)
             .WithMany(m => m.Batches)
             .HasForeignKey(x => x.MedicineId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(x => x.PurchaseRequest)
             .WithMany()
             .HasForeignKey(x => x.PurchaseRequestId)
             .OnDelete(DeleteBehavior.Restrict);

            b.Property(x => x.CurrentQuantity).HasDefaultValue(0);
        }
    }
}
