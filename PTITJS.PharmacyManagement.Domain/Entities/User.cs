using System;
using System.Data;

namespace PTITJS.PharmacyManagement.Domain.Entities
{
    public class User : BaseEntity<Guid>, IAuditable<Guid>
    {
        public string Username { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public bool IsActive { get; set; } = true;


        // Role n-1
        public Guid RoleId { get; set; }
        public Role Role { get; set; } = default!;

        // Supplier extra fields (role kh�c -> null)
        public string? SupplierName { get; set; }
        public int? ReputationScore { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }

        public Guid? CreatedById { get; set; }
        public Guid? UpdatedById { get; set; }
    }
}
