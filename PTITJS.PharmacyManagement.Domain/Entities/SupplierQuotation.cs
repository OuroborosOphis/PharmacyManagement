using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PTITJS.PharmacyManagement.Domain.Entities
{
    public class SupplierQuotation : BaseEntity<Guid>, IAuditable<Guid>
    {
        public Guid RequestId { get; set; }
        public PurchaseRequest Request { get; set; } = default!;

        public Guid SupplierId { get; set; }
        public User Supplier { get; set; } = default!;

        public decimal OfferedPrice { get; set; }
        public DateTime BatchExpiryDate { get; set; }

        public float? AiTotalScore { get; set; }
        public string? Evidence { get; set; }
        public string? Sdk { get; set; }

        public QuoteStatus Status { get; set; } = QuoteStatus.rejected;
        public string? RejectReason { get; set; }

        public Guid? CreatedById { get; set; }
        public Guid? UpdatedById { get; set; }
    }
}
