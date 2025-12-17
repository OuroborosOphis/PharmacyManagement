using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PTITJS.PharmacyManagement.Domain.Entities
{
    public class Category : BaseEntity<Guid>, IAuditable<Guid>
    {
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid? CreatedById { get; set; }
        public Guid? UpdatedById { get; set; }

        public ICollection<MedicineCategory> MedicineCategories { get; set; } = new List<MedicineCategory>();
    }
}
