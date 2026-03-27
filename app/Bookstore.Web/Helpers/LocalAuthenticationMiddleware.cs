using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Bookstore.Web.Helpers
{
    public class LocalAuthenticationMiddleware : IMiddleware
    {
        private const string LocalAuthCookieName = "LocalAuth";

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            if (!context.User.Identity?.IsAuthenticated ?? true)
            {
                if (context.Request.Cookies.TryGetValue(LocalAuthCookieName, out var username) &&
                    !string.IsNullOrWhiteSpace(username))
                {
                    var claims = new[]
                    {
                        new Claim(ClaimTypes.Name, username),
                        new Claim(ClaimTypes.NameIdentifier, username)
                    };
                    var identity = new ClaimsIdentity(claims, "LocalAuth");
                    context.User = new ClaimsPrincipal(identity);
                }
            }

            await next(context);
        }
    }
}
