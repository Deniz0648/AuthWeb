using AuthWeb.Models;
using AuthWeb.Models.ProfileModels;
using Newtonsoft.Json;
using System.Text;


namespace AuthWeb.Services
{
    public class HttpService(HttpClient httpClient)
    {
        private readonly HttpClient _httpClient = httpClient;




        // GET isteği ile veri çekme
        public async Task<ApiResponse<T>?> GetAsync<T>(string url)
        {
            var response = await _httpClient.GetAsync(url);

            // Eğer yanıt başarılıysa
            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                Console.WriteLine("Json Response: " + jsonResponse);
                // JSON yanıtını deseralize et
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse<T>>(jsonResponse);
                Console.WriteLine("API Response: " + apiResponse);
                // API'den gelen yanıtı döndür
                return apiResponse;
            }
            else
            {
                // Başarısız durumda hata mesajı döndür
                return new ApiResponse<T>
                {
                    StatusCode = (int)response.StatusCode,
                    Message = "Veri alınırken bir hata oluştu.",
                    Data = default,
                    Errors = ["Hata oluştu, lütfen tekrar deneyin."]
                };
            }
        }


        public async Task<ApiResponse<TResponse>> PutAsync<TRequest, TResponse>(string url, TRequest data)
        {
            HttpContent content;

            // UpdateMyProfileViewModel için özel işlem
            if (data is UpdateProfileViewModel viewModel)
            {
                var multipartContent = new MultipartFormDataContent();
                if (viewModel.ProfilePicture != null)
                {
                    var fileContent = new StreamContent(viewModel.ProfilePicture.OpenReadStream());
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(viewModel.ProfilePicture.ContentType);
                    multipartContent.Add(fileContent, "ProfilePicture", viewModel.ProfilePicture.FileName);
                }
                multipartContent.Add(new StringContent(viewModel.FullName), nameof(viewModel.FullName));
                multipartContent.Add(new StringContent(viewModel.EmployeeNumber), nameof(viewModel.EmployeeNumber));
                multipartContent.Add(new StringContent(viewModel.ExtensionNumber), nameof(viewModel.ExtensionNumber));
                multipartContent.Add(new StringContent(viewModel.Location), nameof(viewModel.Location));
                multipartContent.Add(new StringContent(viewModel.Unit), nameof(viewModel.Unit));
                multipartContent.Add(new StringContent(viewModel.Title), nameof(viewModel.Title));
                content = multipartContent;
            }
            else
            {
                // Diğer türler için JSON formatında içerik oluştur
                var jsonContent = JsonConvert.SerializeObject(data);
                Console.WriteLine($"API isteği 1: {jsonContent}");
                content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // Content-Type başlığını açıkça belirt
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
            }

            Console.WriteLine($"API url 1: {url}");
            Console.WriteLine($"Content-Type: {content.Headers.ContentType}");

            var response = await _httpClient.PutAsync(url, content);
            Console.WriteLine($"API Yanıtı 1: {response}");

            // Yanıtı JSON string olarak oku
            var jsonResponse = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"API Yanıtı 2: {jsonResponse}");

            // Boş yanıt durumunda default değer oluştur
            if (string.IsNullOrEmpty(jsonResponse))
            {
                if (response.IsSuccessStatusCode)
                {
                    return new ApiResponse<TResponse>
                    {
                        StatusCode = (int)response.StatusCode,
                        Message = "İşlem başarılı, ancak yanıt içeriği boş.",
                        Data = default,
                        Errors = null
                    };
                }
                else
                {
                    return new ApiResponse<TResponse>
                    {
                        StatusCode = (int)response.StatusCode,
                        Message = $"Hata: {response.ReasonPhrase}",
                        Data = default,
                        Errors = ["API'den yanıt alınamadı."]
                    };
                }
            }

            try
            {
                // Yanıtı deserialize et
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse<TResponse>>(jsonResponse);

                if (response.IsSuccessStatusCode)
                {
                    return apiResponse;
                }
                else
                {
                    return new ApiResponse<TResponse>
                    {
                        StatusCode = (int)response.StatusCode,
                        Message = apiResponse?.Message ?? "API'den bir hata mesajı alınamadı.",
                        Errors = apiResponse?.Errors ?? ["Bilinmeyen bir hata oluştu."]
                    };
                }
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"JSON Deserialize hatası: {ex.Message}");
                return new ApiResponse<TResponse>
                {
                    StatusCode = (int)response.StatusCode,
                    Message = $"JSON deserialize hatası: {ex.Message}",
                    Data = default,
                    Errors = [$"Yanıt: {jsonResponse}"]
                };
            }
        }



        public async Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest data)
        {
            try
            {
                // Serialize the request data to JSON
                var jsonContent = JsonConvert.SerializeObject(data);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                Console.WriteLine($"API Request: {jsonContent}");
                Console.WriteLine($"API URL: {url}");

                // Send the POST request
                var response = await _httpClient.PostAsync(url, content);

                // Read the response as a string
                var jsonResponse = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"API Response: {jsonResponse}");

                // Handle empty responses
                if (string.IsNullOrEmpty(jsonResponse))
                {
                    return new ApiResponse<TResponse>
                    {
                        StatusCode = (int)response.StatusCode,
                        Message = response.IsSuccessStatusCode ? "İşlem başarılı, ancak yanıt içeriği boş." : $"Hata: {response.ReasonPhrase}",
                        Data = default,
                        Errors = response.IsSuccessStatusCode ? null : new List<string> { "API'den yanıt alınamadı." }
                    };
                }

                // Deserialize the JSON response
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse<TResponse>>(jsonResponse);

                if (response.IsSuccessStatusCode)
                {
                    return apiResponse;
                }
                else
                {
                    return new ApiResponse<TResponse>
                    {
                        StatusCode = (int)response.StatusCode,
                        Message = apiResponse?.Message ?? "API'den bir hata mesajı alınamadı.",
                        Errors = apiResponse?.Errors ?? ["Bilinmeyen bir hata oluştu."]
                    };
                }
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"JSON Deserialize hatası: {ex.Message}");
                return new ApiResponse<TResponse>
                {
                    StatusCode = 500,
                    Message = $"JSON deserialize hatası: {ex.Message}",
                    Data = default,
                    Errors = ["Yanıt işlenirken bir hata oluştu."]
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Beklenmeyen hata: {ex.Message}");
                return new ApiResponse<TResponse>
                {
                    StatusCode = 500,
                    Message = $"Beklenmeyen hata: {ex.Message}",
                    Data = default,
                    Errors = ["İstek sırasında bir hata oluştu."]
                };
            }
        }

        public async Task<ApiResponse<TResponse>> DeleteAsync<TResponse>(string url)
        {
            try
            {
                Console.WriteLine($"DELETE isteği gönderiliyor: {url}");

                // DELETE isteğini gönder
                var response = await _httpClient.DeleteAsync(url);

                Console.WriteLine($"API Yanıt Durumu: {response.StatusCode}");

                // Yanıt içeriğini oku
                var jsonResponse = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"API Ham Yanıt: {jsonResponse}");

                // Boş yanıt kontrolü
                if (string.IsNullOrEmpty(jsonResponse))
                {
                    return new ApiResponse<TResponse>
                    {
                        StatusCode = (int)response.StatusCode,
                        Message = response.IsSuccessStatusCode
                            ? "Başarılı işlem (boş yanıt)"
                            : $"Hata: {response.ReasonPhrase}",
                        Data = default,
                        Errors = response.IsSuccessStatusCode
                            ? null
                            : new List<string> { "API'den hata mesajı alınamadı" }
                    };
                }

                // JSON deserialize işlemi
                try
                {
                    var apiResponse = JsonConvert.DeserializeObject<ApiResponse<TResponse>>(jsonResponse);

                    // HTTP 200-299 arası başarılı kodlar
                    if (response.IsSuccessStatusCode)
                    {
                        return apiResponse;
                    }

                    // Hata durumunda ek bilgileri doldur
                    return new ApiResponse<TResponse>
                    {
                        StatusCode = (int)response.StatusCode,
                        Message = apiResponse?.Message ?? response.ReasonPhrase,
                        Errors = apiResponse?.Errors ?? ["Bilinmeyen hata"]
                    };
                }
                catch (JsonException ex)
                {
                    Console.WriteLine($"JSON Deserialize hatası: {ex.Message}");
                    return new ApiResponse<TResponse>
                    {
                        StatusCode = (int)response.StatusCode,
                        Message = "Geçersiz yanıt formatı",
                        Errors = [$"Deserialize hatası: {ex.Message}", jsonResponse]
                    };
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Ağ hatası: {ex.Message}");
                return new ApiResponse<TResponse>
                {
                    StatusCode = 500,
                    Message = "Sunucuya ulaşılamıyor",
                    Errors = [ex.Message]
                };
            }
        }



        //// DELETE isteği ile veri silme
        //public async Task<bool> DeleteAsync(string url)
        //{
        //    var response = await _httpClient.DeleteAsync(url);
        //    return response.IsSuccessStatusCode;
        //}
    }
}
