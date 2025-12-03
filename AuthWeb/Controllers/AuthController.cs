using AuthWeb.Helpers;
using AuthWeb.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AuthWeb.Models.AuthModels;

namespace AuthWeb.Controllers
{
    public class AuthController(AuthHttpService autHttpService, AuthService authService) : Controller
    {
        private readonly AuthHttpService _autHttpService = autHttpService;
        private readonly AuthService _authService = authService;

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginModel());
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel loginModel)
        {
            if (!ModelState.IsValid)
            {
                return View(loginModel);
            }

            try
            {
                var response = await _autHttpService.LoginAsync(loginModel);

                if (response == null)
                {
                    ModelState.AddModelError(string.Empty, "Giriş başarısız. Lütfen tekrar deneyin.");
                    return View(loginModel);
                }

                var accessToken = response.AccessToken;
                var refreshToken = response.RefreshToken;
                //var refreshTokenExpiration = response.RefreshTokenExpiration;
                //DateTimeOffset refreshTokenExpirationOffset = new(refreshTokenExpiration, TimeSpan.Zero);

                var tokenClaims = JwtHelper.DecodeToken(accessToken);

                if (tokenClaims == null)
                {
                    ModelState.AddModelError(string.Empty, "Kimlik doğrulama başarısız.");
                    return View(loginModel);
                }
                var claims = new List<Claim>
        {
            new(ClaimTypes.Name, tokenClaims.UserName ?? "Unknown"),
            new(ClaimTypes.NameIdentifier, tokenClaims.UserId ?? "Unknown"),
            new("FullName", tokenClaims.FullName ?? "Unknown"),
        };

                foreach (var role in tokenClaims.Roles ?? [])
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                await HttpContext.SignInAsync(
    CookieAuthenticationDefaults.AuthenticationScheme,
    claimsPrincipal,
    new AuthenticationProperties
    {
        IsPersistent = true,
        AllowRefresh = true,
        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
    });

                Response.Cookies.Append("AccessToken", accessToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddDays(30)
                });

                Response.Cookies.Append("RefreshToken", refreshToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddDays(30)
                });

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                // Loglama için ILogger kullanabilirsiniz
                ModelState.AddModelError(string.Empty, $"Giriş sırasında bir hata oluştu. {ex}");
                return View(loginModel);
            }
        }


        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return RedirectToAction("Login");
        }
    }
}