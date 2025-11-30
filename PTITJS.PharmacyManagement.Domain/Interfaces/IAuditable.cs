namespace PTITJS.PharmacyManagement.Domain.Entities
{
    public interface IAuditable
    {
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? CreatedById { get; set; }
        public int? UpdatedById { get; set; }
    }
}

// Note:
// This interface is legacy and no longer used directly in entity classes.
// Interface should only define behaviors and should not be abused as a data holder.
// Auditable fields are now delare only in the BaseEntity class and configure via PharmacyContext.Auditing.cs