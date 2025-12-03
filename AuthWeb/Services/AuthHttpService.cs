using Newtonsoft.Json;
using System.Text;
using AuthWeb.Models.AuthModels;

namespace AuthWeb.Services
{
    public class AuthHttpService(HttpClient httpClient, ILogger<AuthHttpService> logger)
    {
        private readonly HttpClient _httpClient = httpClient;
        private readonly ILogger<AuthHttpService> _logger = logger;

        public async Task<AuthResponse?> LoginAsync(LoginModel model)
        {
            string endpoint = "Auth/login";

            var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(endpoint, content);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<AuthResponse>(jsonResponse);
                }

                _logger.LogWarning("Login attempt failed. Status Code: {StatusCode}", response.StatusCode);

                return null; // Kullanıcıya genel bir hata mesajı göstereceğiz
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "HTTP request failed during login.");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during login.");
                return null;
            }
        }
    }

}