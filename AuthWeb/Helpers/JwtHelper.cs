using AuthWeb.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace AuthWeb.Helpers
{
    public static class JwtHelper
    {
        public static TokenClaimsModel DecodeToken(string token)
        {
            if (string.IsNullOrEmpty(token))
                return new TokenClaimsModel // Boş değerlerle döndürüyoruz.
                {
                    UserId = string.Empty,
                    UserName = string.Empty,
                    FullName = string.Empty,
                    EmployeeNumber = string.Empty,
                    Unit = string.Empty,
                    Title = string.Empty,
                    Roles = [], // Boş bir liste
                    Expiration = DateTime.UtcNow // Geçersiz bir tarih
                };

            var handler = new JwtSecurityTokenHandler();

            if (handler.ReadToken(token) is not JwtSecurityToken jsonToken)
                return new TokenClaimsModel // JSON token hatalıysa da boş değerlerle dönüyoruz
                {
                    UserId = string.Empty,
                    UserName = string.Empty,
                    FullName = string.Empty,
                    EmployeeNumber = string.Empty,
                    Unit = string.Empty,
                    Title = string.Empty,
                    Roles = [], // Boş bir liste
                    Expiration = DateTime.UtcNow // Geçersiz bir tarih
                };

            var claims = jsonToken.Claims;

            return new TokenClaimsModel
            {
                UserId = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value ?? string.Empty,
                UserName = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value ?? string.Empty,
                FullName = claims.FirstOrDefault(c => c.Type == "FullName")?.Value ?? string.Empty,
                EmployeeNumber = claims.FirstOrDefault(c => c.Type == "EmployeeNumber")?.Value ?? string.Empty,
                Unit = claims.FirstOrDefault(c => c.Type == "Unit")?.Value ?? string.Empty,
                Title = claims.FirstOrDefault(c => c.Type == "Title")?.Value ?? string.Empty,
                Roles = claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList(),
                Expiration = DateTimeOffset.FromUnixTimeSeconds(long.Parse(claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp)?.Value ?? "0")).UtcDateTime
            };
        }
    }
}