using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PTITJS.PharmacyManagement.Domain.Entities
{
    public class PurchaseRequest : BaseEntity<Guid>, IAuditable<Guid>
    {
        
        public Guid CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = default!;

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public DateTime QuotationDeadline { get; set; }

      
        public Guid MedicineId { get; set; }
        public Medicine Medicine { get; set; } = default!;

        public int CurrentStock { get; set; }
        public int RequestedQuantity { get; set; }
        public string? InternalNote { get; set; }

       
        public Guid? QuotationId { get; set; }
        public SupplierQuotation? Quotation { get; set; }

        public Guid? SupplierId { get; set; }            
        public User? Supplier { get; set; }

        public string? SupplierNote { get; set; }
        public decimal? TotalAmount { get; set; }

       
        public string Status { get; set; } = "Pending";  // Pending/Processing/Ordered/Received/Cancelled

      
        public Guid? CreatedById { get; set; }
        public Guid? UpdatedById { get; set; }

       
        public ICollection<SupplierQuotation> SupplierQuotations { get; set; } = new List<SupplierQuotation>();
    }
}
