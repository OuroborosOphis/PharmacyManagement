using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace PTITJS.PharmacyManagement.WebAPI.Middleware
{
    // Mock auth middleware for testing
    // If the request contains header `Authorization: Mock <id>:<username>`
    // it sets HttpContext.User with NameIdentifier and Name claims.
    public class MockAuthMiddleware
    {
        private readonly RequestDelegate _next;

        public MockAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Headers.TryGetValue("Authorization", out var header))
            {
                var val = header.ToString();
                if (val.StartsWith("Mock "))
                {
                    var payload = val.Substring("Mock ".Length).Trim();
                    // expected format: id:username  or id
                    var parts = payload.Split(':');
                    var claims = new System.Collections.Generic.List<Claim>();
                    if (int.TryParse(parts[0], out var id)) claims.Add(new Claim(ClaimTypes.NameIdentifier, id.ToString()));
                    if (parts.Length > 1 && !string.IsNullOrEmpty(parts[1])) claims.Add(new Claim(ClaimTypes.Name, parts[1]));

                    var identity = new ClaimsIdentity(claims, "Mock");
                    context.User = new ClaimsPrincipal(identity);
                }
            }

            await _next(context);
        }
    }
}
