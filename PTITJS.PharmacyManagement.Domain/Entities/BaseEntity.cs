using System;

namespace PTITJS.PharmacyManagement.Domain.Entities
{
    public abstract class BaseEntity : IAuditable
    {
        public Guid Id { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public int? CreatedById { get; set; }
        public int? UpdatedById { get; set; }
    }
}
