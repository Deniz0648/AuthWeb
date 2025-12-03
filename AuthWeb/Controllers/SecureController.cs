using AuthWeb.Models.SecureModels;
using AuthWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthWeb.Controllers
{
    public class SecureController(HttpService httpService) : Controller
    {
        private readonly HttpService _httpService = httpService;

        [Authorize]
        public async Task<IActionResult> Data()
        {
            // API'den güvenli veriyi almak için GET isteği
            var apiResponse = await _httpService.GetAsync<SecureData>("Secure/data");

            // Yanıtın doğru şekilde geldiğini ve hata olmadığını kontrol et
            if (apiResponse == null || apiResponse.StatusCode != 200 || apiResponse.Data == null)
            {
                // Eğer yanıt başarısızsa, hata mesajı ekleyip yönlendir
                TempData.AddErrorMessage(apiResponse?.Message ?? "Veri alınırken bir hata oluştu.");
                return RedirectToAction("Index", "Home");
            }

            // Başarılı yanıt geldiğinde, veriyi al
            var data = apiResponse.Data;

            // Eğer veri null ise, boş bir modelle View'e dön
            if (data == null)
            {
                return View(new SecureData());
            }
            TempData.AddSuccessMessage(apiResponse.Message);
            // Veriyi View'e ilet
            return View(data);
        }

    }

}
