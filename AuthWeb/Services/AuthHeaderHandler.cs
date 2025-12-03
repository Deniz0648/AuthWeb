namespace AuthWeb.Services
{

    public class AuthHeaderHandler(
        ITokenService tokenService,
        AuthService authService,
        ILogger<AuthHeaderHandler> logger) : DelegatingHandler
    {
        private readonly ITokenService _tokenService = tokenService;
        private readonly AuthService _authService = authService;
        private readonly ILogger<AuthHeaderHandler> _logger = logger;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            TryAddAuthorizationHeader(request);

            var response = await base.SendAsync(request, cancellationToken);
            _logger.LogDebug("İstek tamamlandı. Durum Kodu: {StatusCode}", response.StatusCode);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                _logger.LogInformation("401 Unauthorized yanıtı alındı. Token yenileme deneniyor...");

                var refreshedResponse = await TryRefreshAndRetry(request, cancellationToken);
                if (refreshedResponse != null)
                {
                    return refreshedResponse;
                }

                // Yenileme başarısız olursa, kimlik doğrulama başarısızlığını işle
                await HandleAuthenticationFailure();
            }

            return response;
        }

        private void TryAddAuthorizationHeader(HttpRequestMessage request)
        {
            var accessToken = _tokenService.GetAccessToken();
            _logger.LogDebug("Yetkilendirme ile istek hazırlanıyor...");

            if (!string.IsNullOrEmpty(accessToken))
            {
                _logger.LogDebug("İsteğe access token ekleniyor");
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            }
            else
            {
                _logger.LogWarning("İstek için kullanılabilir access token yok");
            }
        }

        private async Task<HttpResponseMessage?> TryRefreshAndRetry(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var refreshToken = _tokenService.GetRefreshToken();
            if (string.IsNullOrEmpty(refreshToken))
            {
                _logger.LogWarning("Refresh token mevcut değil. İstek tekrar edilemiyor.");
                return null;
            }

            _logger.LogInformation("Access token yenileme deneniyor...");
            var newAccessToken = await _tokenService.RefreshTokenAsync();

            if (!string.IsNullOrEmpty(newAccessToken))
            {
                _logger.LogInformation("Yeni access token başarıyla alındı. İstek tekrarlanıyor...");

                // İsteği yeniden kullanmak için klonlamamız gerekiyor
                var clonedRequest = CloneHttpRequestMessage(request);
                clonedRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", newAccessToken);

                return await base.SendAsync(clonedRequest, cancellationToken);
            }

            _logger.LogWarning("Token yenileme başarısız oldu. İstek tekrar edilemiyor.");
            return null;
        }

        private async Task HandleAuthenticationFailure()
        {
            _logger.LogWarning("Token yenileme girişiminden sonra kimlik doğrulama başarısız oldu. Kullanıcı oturumu kapatılıyor.");
            try
            {
                await _authService.LogoutAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kimlik doğrulama başarısızlığı sonrası oturum kapatma sırasında hata");
            }
        }

        private static HttpRequestMessage CloneHttpRequestMessage(HttpRequestMessage request)
        {
            var clone = new HttpRequestMessage(request.Method, request.RequestUri)
            {
                Content = request.Content,
                Version = request.Version
            };

            foreach (var header in request.Headers)
            {
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            foreach (var property in request.Options)
            {
                clone.Options.TryAdd(property.Key, property.Value);
            }

            return clone;
        }
    }
}











//public class AuthHeaderHandler(ITokenService tokenService, AuthService authService) : DelegatingHandler
//{
//    private readonly ITokenService _tokenService = tokenService;
//    private readonly AuthService _authService = authService;

//    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
//    {
//        var accessToken = _tokenService.GetAccessToken();
//        Console.WriteLine("İstek gönderiliyor...");
//        if (!string.IsNullOrEmpty(accessToken))
//        {
//            Console.WriteLine($"Mevcut Access Token kullanılıyor: {accessToken}");
//            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
//        }

//        var response = await base.SendAsync(request, cancellationToken);
//        Console.WriteLine($"İstek tamamlandı. Status Code: {response.StatusCode}");

//        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
//        {
//            Console.WriteLine("401 Unauthorized hatası alındı. Refresh token ile yenileme işlemi başlatılıyor...");
//            var refreshToken = _tokenService.GetRefreshToken();

//            if (!string.IsNullOrEmpty(refreshToken))
//            {
//                Console.WriteLine("Refresh Token bulundu. Yeni Access Token alınıyor...");
//                var newAccessToken = await _tokenService.RefreshTokenAsync();

//                if (!string.IsNullOrEmpty(newAccessToken))
//                {
//                    Console.WriteLine($"Yeni Access Token alındı: {newAccessToken}");
//                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", newAccessToken);
//                    Console.WriteLine($"İstek tamamlandı. Status Code: {response.StatusCode}");
//                    return await base.SendAsync(request, cancellationToken);
//                }
//                else
//                {
//                    // Token yenileme başarısız oldu, kullanıcıyı oturum açma sayfasına yönlendir
//                    Console.WriteLine("Token yenileme başarısız. Kullanıcı oturumu kapatılıyor.");
//                    // Örneğin: _navigationManager.NavigateTo("/login");
//                    await _authService.LogoutAsync();
//                }
//            }
//            else
//            {
//                // RefreshToken bulunamadı, kullanıcıyı oturum açma sayfasına yönlendir
//                Console.WriteLine("Refresh Token bulunamadı. Kullanıcı oturumu kapatılıyor.");
//                // Örneğin: _navigationManager.NavigateTo("/login");
//                await _authService.LogoutAsync();
//            }
//        }

//        return response;
//    }
//}
