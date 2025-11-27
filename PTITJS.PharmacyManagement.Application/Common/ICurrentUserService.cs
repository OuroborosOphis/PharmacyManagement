namespace PTITJS.PharmacyManagement.Application.Common
{
    public interface ICurrentUserService
    {
        int? UserId { get; }
        string? Username { get; }
    }
}
