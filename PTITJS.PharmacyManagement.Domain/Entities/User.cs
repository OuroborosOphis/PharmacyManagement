using System;

namespace PTITJS.PharmacyManagement.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = null!;
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public string? PasswordHash { get; set; }
    }
}
