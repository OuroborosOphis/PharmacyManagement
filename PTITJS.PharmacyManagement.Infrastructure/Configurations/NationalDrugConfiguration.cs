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
    public class NationalDrugConfiguration : IEntityTypeConfiguration<NationalDrug>
    {
        public void Configure(EntityTypeBuilder<NationalDrug> b)
        {
            b.ToTable("NationalDrugs");
            b.HasKey(x => x.Id);

            b.HasIndex(x => x.RegistrationNumber).IsUnique();

            b.Property(x => x.RegistrationNumber).IsRequired().HasMaxLength(100);
            b.Property(x => x.DrugName).IsRequired().HasMaxLength(255);
            b.Property(x => x.DosageForm).IsRequired().HasMaxLength(100);

            b.Property(x => x.ActiveIngredients).IsRequired().HasMaxLength(2000);
            b.Property(x => x.Manufacturer).IsRequired().HasMaxLength(255);
            b.Property(x => x.PackagingStandard).IsRequired().HasMaxLength(255);

            b.Property(x => x.DeclaredPrice).HasColumnType("decimal(18,2)");
        }
    }
}
