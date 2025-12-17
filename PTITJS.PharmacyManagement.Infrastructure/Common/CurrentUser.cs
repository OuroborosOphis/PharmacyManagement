namespace PTITJS.PharmacyManagement.Infrastructure.Common
{
    // Concrete request-scoped holder for current user information.
    public class CurrentUser
    {
        public Guid? UserId { get; set; }
        public string? Username { get; set; }
    }
}
