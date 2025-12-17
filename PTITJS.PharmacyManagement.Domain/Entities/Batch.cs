using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PTITJS.PharmacyManagement.Domain.Entities
{
    public class Batch : BaseEntity<Guid>, IAuditable<Guid>
    {
        public Guid MedicineId { get; set; }
        public Medicine Medicine { get; set; } = default!;

        public Guid PurchaseRequestId { get; set; }
        public PurchaseRequest PurchaseRequest { get; set; } = default!;

        public DateTime ExpiryDate { get; set; }
        public DateTime InboundDate { get; set; } = DateTime.UtcNow;
        public int CurrentQuantity { get; set; }

        public Guid? CreatedById { get; set; }
        public Guid? UpdatedById { get; set; }
    }
}
