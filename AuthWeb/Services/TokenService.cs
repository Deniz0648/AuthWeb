using AuthWeb.Helpers;
using AuthWeb.Models;
using AuthWeb.Models.AuthModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Newtonsoft.Json;
using System.Configuration;
using System.Security.Claims;

namespace AuthWeb.Services
{
    public interface ITokenService
    {
        string? GetAccessToken();
        string? GetRefreshToken();
        Task<string?> RefreshTokenAsync();
    }

    public class TokenService(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor,
        ILogger<TokenService> logger, IConfiguration configuration) : ITokenService
    {
        private readonly HttpClient _httpClient = httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly ILogger<TokenService> _logger = logger;
        private readonly IConfiguration _configuration= configuration;

        public string? GetAccessToken()
        {
            var accessToken = _httpContextAccessor.HttpContext?.Request.Cookies["AccessToken"];
            _logger.LogDebug("Mevcut Access Token alındı: {TokenExists}", !string.IsNullOrEmpty(accessToken));
            return accessToken;
        }

        public string? GetRefreshToken()
        {
            var refreshToken = _httpContextAccessor.HttpContext?.Request.Cookies["RefreshToken"];
            _logger.LogDebug("Mevcut Refresh Token alındı: {TokenExists}", !string.IsNullOrEmpty(refreshToken));
            return refreshToken;
        }

        public async Task<string?> RefreshTokenAsync()
        {
            _logger.LogInformation("RefreshToken işlemi başlatıldı...");
            var refreshToken = GetRefreshToken();
            var accessToken = GetAccessToken();

            if (string.IsNullOrEmpty(refreshToken))
            {
                _logger.LogWarning("Refresh token bulunamadı. Kimlik doğrulama yenilenemez.");
                return null;
            }

            if (string.IsNullOrEmpty(accessToken))
            {
                _logger.LogWarning("Yenileme girişimi sırasında Access token bulunamadı.");
                // Sadece refresh token kullanarak yenileme girişimine devam et
            }

            var refreshTokenModel = new RefreshTokenModel
            {
                AccessToken = accessToken ?? string.Empty,
                RefreshToken = refreshToken
            };

            try
            {
                _logger.LogDebug("API'ye refresh token isteği gönderiliyor...");
                var refreshApiUrl = _configuration["AppSettings:RefreshApiUrl"];
                var response = await _httpClient.PostAsJsonAsync(refreshApiUrl, refreshTokenModel);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var authResponse = JsonConvert.DeserializeObject<AuthResponse>(jsonResponse);

                    if (authResponse != null && !string.IsNullOrEmpty(authResponse.AccessToken))
                    {
                        _logger.LogInformation("Yeni access token başarıyla alındı");
                        await UpdateAuthenticationAsync(authResponse);
                        return authResponse.AccessToken;
                    }
                    else
                    {
                        _logger.LogWarning("Kimlik doğrulama API'sinden geçersiz yanıt alındı");
                    }
                }
                else
                {
                    _logger.LogWarning("Token yenileme başarısız oldu. Durum kodu: {StatusCode}", response.StatusCode);
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Token yenileme sırasında ağ hatası");
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Kimlik doğrulama yanıtını ayrıştırma hatası");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Token yenileme sırasında beklenmeyen hata");
            }

            return null;
        }

        private async Task UpdateAuthenticationAsync(AuthResponse authResponse)
        {
            var tokenClaims = JwtHelper.DecodeToken(authResponse.AccessToken);
            var context = _httpContextAccessor.HttpContext;

            if (context == null)
            {
                _logger.LogWarning("Kimlik doğrulama güncellemesi sırasında HttpContext mevcut değil");
                return;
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

            // Çözüm 2: Alternatif olarak, eğer RefreshTokenExpiration bir DateTime ise
            //DateTime? expirationDateTime = authResponse.RefreshTokenExpiration as DateTime?;
            //DateTimeOffset refreshTokenExpirationOffset = expirationDateTime.HasValue
            //    ? new DateTimeOffset(expirationDateTime.Value)
            //    : DateTimeOffset.Now.AddDays(1);

            await context.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                claimsPrincipal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    AllowRefresh = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
                });

            UpdateTokens(authResponse.AccessToken, authResponse.RefreshToken /*refreshTokenExpirationOffset*/);
        }

        private void UpdateTokens(string accessToken, string refreshToken /*DateTimeOffset refreshTokenExpiration*/)
        {
            _logger.LogDebug("Çerezlerdeki token'lar güncelleniyor...");
            var context = _httpContextAccessor.HttpContext;

            if (context == null)
            {
                _logger.LogWarning("Token güncellemesi sırasında HttpContext mevcut değil");
                return;
            }

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(30)
            };

            context.Response.Cookies.Append("AccessToken", accessToken, cookieOptions);
            context.Response.Cookies.Append("RefreshToken", refreshToken, cookieOptions);
            _logger.LogInformation("Token'lar başarıyla güncellendi");
        }
    }
}
