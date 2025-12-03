using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace AuthWeb.Services
{
    public class AuthService(IHttpContextAccessor httpContextAccessor)
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public async Task LogoutAsync()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                // Oturumu kapat (SignOut)
                await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                // AccessToken ve RefreshToken çerezlerini sil
                httpContext.Response.Cookies.Delete("AccessToken");
                httpContext.Response.Cookies.Delete("RefreshToken");

            }
            else
            {
                throw new InvalidOperationException("HTTP Context is not available.");
            }
        }
    }
}
