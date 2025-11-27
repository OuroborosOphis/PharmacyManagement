using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using PTITJS.PharmacyManagement.Application.Common;

namespace PTITJS.PharmacyManagement.WebAPI.Common
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? UserId
        {
            get
            {
                var idValue = _httpContextAccessor.HttpContext?.User?
                    .FindFirstValue(ClaimTypes.NameIdentifier);
                
                if (int.TryParse(idValue, out var id))
                    return id;

                // No numeric id found in claims -> return null to indicate anonymous/no user
                return null;
            }
        }

        public string? Username => _httpContextAccessor.HttpContext?.User?.Identity?.Name;
    }
}

/*
Claims nằm trong JWT:

var claims = new[] {
  new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // numeric id as string
  new Claim(ClaimTypes.Name, user.UserName),
  new Claim(ClaimTypes.Email, user.Email),
  new Claim(ClaimTypes.Role, "Admin")
};

var token = new JwtSecurityToken(..., claims: claims, ...);

-> khi request có thể lấy id or username trong claims để xác định user

*/