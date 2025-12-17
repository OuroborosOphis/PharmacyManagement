using System;

namespace PTITJS.PharmacyManagement.Domain.Entities
{
    public class Medicine : BaseEntity<Guid>, IAuditable<Guid>
    {
        public Guid NationalDrugId { get; set; }
        public NationalDrug NationalDrug { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string? ImageUrl { get; set; }

        public int MinStockLevel { get; set; }
        public int TotalStockQuantity { get; set; }

        public Guid? CreatedById { get; set; }
        public Guid? UpdatedById { get; set; }

        public ICollection<Batch> Batches { get; set; } = new List<Batch>();

        public ICollection<MedicineCategory> MedicineCategories { get; set; } = new List<MedicineCategory>();
    }
}
