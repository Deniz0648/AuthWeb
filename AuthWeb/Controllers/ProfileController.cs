using AuthWeb.Models.ProfileModels;
using AuthWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace AuthWeb.Controllers
{
    [Authorize]
    public class ProfileController(HttpService httpService) : Controller
    {
        private readonly HttpService _httpService = httpService;


        public async Task<IActionResult> MyProfile()
        {
            // API'den profil bilgilerini al
            var apiResponse = await _httpService.GetAsync<MyProfileViewModel>("Profile/my-profile");

            // API yanıtı null veya başarısız ise, hata mesajı ekleyip yönlendir
            if (apiResponse == null || apiResponse.StatusCode != 200 || apiResponse.Data == null)
            {
                TempData.AddErrorMessage(apiResponse?.Message ?? "Profil bilgileri alınırken bir hata oluştu.");
                return RedirectToAction("Index", "Home");
            }

            // Başarılı bir yanıt alındıysa, profil verilerini al
            var result = apiResponse.Data;

            // Eğer result null ise, boş bir model oluştur
            result ??= new MyProfileViewModel();

            // Profil bilgilerini ve güncelleme formunu ViewModel'e ata
            var viewModel = new ProfileViewModel
            {
                MyProfile = result, // Eğer result null olursa yeni bir MyProfileViewModel oluşturulmuştu
                UpdateProfile = new UpdateProfileViewModel
                {
                    FullName = result.FullName ?? string.Empty,  // Null olursa boş string atanır
                    EmployeeNumber = result.EmployeeNumber ?? string.Empty,
                    ExtensionNumber = result.ExtensionNumber ?? string.Empty,
                    Location = result.Location ?? string.Empty,
                    Unit = result.Unit ?? string.Empty,
                    Title = result.Title ?? string.Empty,
                    ProfilePicture = null
                },
                ChangePassword = new ChangePasswordViewModel
                {
                    CurrentPassword = string.Empty,
                    NewPassword = string.Empty,
                    ConfirmPassword = string.Empty
                }
            };

            // Profil verisini başarıyla alındığına dair mesaj
            TempData.AddToastMessage(apiResponse.Message);

            // Görüntüleme için viewModel'i döndür
            return View(viewModel);
        }





        public async Task<IActionResult> UpdateMyProfile(UpdateProfileViewModel model)
        {
            // Boş alanları string.Empty olarak ayarla
            model.NormalizeEmptyFields();

            // Profil fotoğrafını doğrula
            if (!model.IsProfilePictureValid(out string errorMessage))
            {
                TempData.AddErrorMessage(errorMessage);
                return RedirectToAction("MyProfile", "Profile");
            }

            // API'yi çağır
            var result = await _httpService.PutAsync<UpdateProfileViewModel, UpdateProfileViewModel>("Profile/my-profile", model);

            // API yanıtını kontrol et
            if (result == null || result.StatusCode != 200)
            {
                TempData.AddErrorMessage(result?.Message ?? "Profil güncellenirken bir hata oluştu.");
                return RedirectToAction("MyProfile", "Profile");
            }

            // Başarıyla güncellenen verileri TempData'ya kaydet
            TempData.AddSuccessMessage(result.Message);
            // Serialize the model to JSON string
            //TempData["UpdatedProfileData"] = JsonConvert.SerializeObject(result.Data);  // Yeni profil verisini JSON olarak kaydediyoruz

            // Profil sayfasına yönlendir
            return RedirectToAction("MyProfile", "Profile");
        }


        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            // Validate the model
            if (!ModelState.IsValid)
            {
                TempData.AddErrorMessage("Geçersiz veri. Lütfen tüm alanları doğru şekilde doldurun.");
                return RedirectToAction("MyProfile", "Profile");
            }

            // Call the PostAsync method to send the request
            var result = await _httpService.PostAsync<ChangePasswordViewModel, object>("Profile/change-password", model);

            // Check the API response
            if (result == null)
            {
                TempData.AddErrorMessage("API'den yanıt alınamadı. Lütfen daha sonra tekrar deneyin.");
                return RedirectToAction("MyProfile", "Profile");
            }

            if (result.StatusCode != 200)
            {
                // Handle errors
                var errorMessages = new List<string> { result.Message };

                // Add detailed error messages if available
                if (result.Errors != null && result.Errors.Any())
                {
                    errorMessages.AddRange(result.Errors);
                }

                // Hata mesajlarını düzgün bir şekilde birleştir
                string formattedErrors = string.Join(" - ", errorMessages);

                TempData.AddErrorMessage(formattedErrors);

                return RedirectToAction("MyProfile", "Profile");
            }

            // Handle success
            TempData.AddSuccessMessage(result.Message ?? "Şifre başarıyla güncellendi.");

            // Redirect to the profile page
            return RedirectToAction("MyProfile", "Profile");
        }
    }
}
