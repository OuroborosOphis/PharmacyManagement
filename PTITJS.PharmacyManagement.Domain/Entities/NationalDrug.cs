using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PTITJS.PharmacyManagement.Domain.Entities
{
    public class NationalDrug : BaseEntity<Guid>, IAuditable<Guid>
    {
        public string RegistrationNumber { get; set; } = default!;
        public string DrugName { get; set; } = default!;
        public string DosageForm { get; set; } = default!;
        public string ActiveIngredients { get; set; } = default!;
        public string Manufacturer { get; set; } = default!;
        public string PackagingStandard { get; set; } = default!;
        public decimal DeclaredPrice { get; set; }
        public bool IsRevoked { get; set; }

        public Guid? CreatedById { get; set; }
        public Guid? UpdatedById { get; set; }

        // 1-1 Medicine
        public Medicine Medicine { get; set; } = default!;
    }
}
