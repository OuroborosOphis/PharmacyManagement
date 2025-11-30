using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using PTITJS.PharmacyManagement.Infrastructure.Common;

namespace PTITJS.PharmacyManagement.WebAPI.Middleware
{
    public class CurrentUserMiddleware
    {
        private readonly RequestDelegate _next;

        public CurrentUserMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, CurrentUser currentUser)
        {
            var idValue = context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(idValue, out var id))
                currentUser.UserId = id;

            currentUser.Username = context.User?.Identity?.Name;

            await _next(context);
        }
    }
}
