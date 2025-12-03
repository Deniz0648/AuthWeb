using Microsoft.AspNetCore.Mvc;
using AuthWeb.Services;
using AuthWeb.Models.ProfileModels;
using AuthWeb.Models.AdminModels;
using AuthWeb.Models.AuthModels;
using Microsoft.AspNetCore.Authorization;

namespace AuthWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController(HttpService httpService) : Controller
    {

        private readonly HttpService _httpService = httpService;

        public async Task<IActionResult> AdminPanel()
        {
            var roleResponse = await _httpService.GetAsync<List<RoleViewModel>>("Admin/roles");
            var PeopleResponse = await _httpService.GetAsync<List<AllPeopleViewModel>>("Admin/users");
            
            if (PeopleResponse == null)
            {
                TempData.AddErrorMessage(PeopleResponse!.Message);
                var data = new AdminViewModel
                {
                    Roles = [],
                    People = [],
                    UpdateProfile = new UpdateProfileViewModel(),
                    RegisterModel = new RegisterViewModel()
                };
                return View(data);
            }

            var roleResult = roleResponse!.Data ?? [];
            var PeopleResult = PeopleResponse.Data ?? [];

            TempData.AddToastMessage(PeopleResponse.Message);

            var model = new AdminViewModel
            {
                Roles = roleResult,
                People = PeopleResult,
                UpdateProfile = new UpdateProfileViewModel(),
                RegisterModel = new RegisterViewModel()

            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUserProfile(string username, UpdateProfileViewModel model)
        {
            // Boş alanları string.Empty olarak ayarla
            model.NormalizeEmptyFields();

            // Profil fotoğrafını doğrula
            if (!model.IsProfilePictureValid(out string errorMessage))
            {
                TempData.AddErrorMessage(errorMessage);
                return RedirectToAction("AdminPanel", "Admin");
            }

            // API'yi çağır
            var result = await _httpService.PutAsync<UpdateProfileViewModel, UpdateProfileViewModel>($"Admin/users/{username}", model);

            // API yanıtını kontrol et
            if (result == null || result.StatusCode != 200)
            {
                TempData.AddErrorMessage(result?.Message ?? "Profil güncellenirken bir hata oluştu.");
                return RedirectToAction("AdminPanel", "Admin");
            }

            // Başarıyla güncellenen verileri TempData'ya kaydet
            TempData.AddSuccessMessage(result.Message);
            // Serialize the model to JSON string
            //TempData["UpdatedProfileData"] = JsonConvert.SerializeObject(result.Data);  // Yeni profil verisini JSON olarak kaydediyoruz

            // Profil sayfasına yönlendir
            return RedirectToAction("AdminPanel", "Admin");
        }


        [HttpPost]
        public async Task<IActionResult> RegisterUser(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData.AddErrorMessage("Gönderilen veri uyumsuz");
                return RedirectToAction("AdminPanel", "Admin");
            }

            try
            {
                var result = await _httpService.PostAsync<RegisterViewModel, object>("Admin/register", model);

                if (result == null || result.StatusCode != 201)
                {
                    TempData.AddErrorMessage(result?.Message ?? "Kullanıcı Oluşturulurken bir hata oluştu.");
                    return RedirectToAction("AdminPanel", "Admin");
                }

                TempData.AddSuccessMessage(result.Message);
                return RedirectToAction("AdminPanel", "Admin");
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage("Bir hata oluştu: " + ex.Message);
                return RedirectToAction("AdminPanel", "Admin");
            }
        }


        [HttpPost]
        public async Task<IActionResult> ResetUserPassword(string username, ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("AdminPanel", "Admin");
            }

            try
            {
                var result = await _httpService.PostAsync<ResetPasswordViewModel, object>($"Admin/{username}/reset-password", model);

                if (result == null || result.StatusCode != 200)
                {
                    TempData.AddErrorMessage($"Status Code: {result?.StatusCode}, Message: {result?.Message ?? "Kullanıcı şifresi değiştirilirken bir hata oluştu."}");
                    return RedirectToAction("AdminPanel", "Admin");
                }

                TempData.AddSuccessMessage(result.Message);
                return RedirectToAction("AdminPanel", "Admin");
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage("Bir hata oluştu: " + ex.Message);
                return RedirectToAction("AdminPanel", "Admin");
            }
        }


        [HttpPost]
        public async Task<IActionResult> DeleteUser(string username)
        {
            try
            {
                var result = await _httpService.DeleteAsync<object>($"Admin/{username}");

                if (result == null || result.StatusCode != 200)
                {
                    TempData.AddErrorMessage($"Status Code: {result?.StatusCode}, Message: {result?.Message ?? "Kullanıcı şifresi değiştirilirken bir hata oluştu."}");
                    return RedirectToAction("AdminPanel", "Admin");
                }

                TempData.AddSuccessMessage(result.Message);
                return RedirectToAction("AdminPanel", "Admin");
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage("Bir hata oluştu: " + ex.Message);
                return RedirectToAction("AdminPanel", "Admin");
            }
        }


        [HttpPost]
        public async Task<IActionResult> CreateRole(CreateRoleModel model)
        {   
            if (!ModelState.IsValid)    
            {
                TempData.AddErrorMessage("Gönderilen veri uyumsuz");
                return RedirectToAction("AdminPanel", "Admin");
            }

            try
            {
                var result = await _httpService.PostAsync<CreateRoleModel, object>("Admin/create-role", model);

                if (result == null || result.StatusCode != 200)
                {
                    TempData.AddErrorMessage(result?.Message ?? "Rol Oluşturulurken bir hata oluştu.");
                    return RedirectToAction("AdminPanel", "Admin");
                }

                TempData.AddSuccessMessage(result.Message);
                return RedirectToAction("AdminPanel", "Admin");
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage("Bir hata oluştu: " + ex.Message);
                return RedirectToAction("AdminPanel", "Admin");
            }
        }



        [HttpPost]
        public async Task<IActionResult> AssingRole(AssignRoleModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData.AddErrorMessage("Gönderilen veri uyumsuz");
                return RedirectToAction("AdminPanel", "Admin");
            }

            try
            {
                var result = await _httpService.PostAsync<AssignRoleModel, object>("Admin/assign-roles", model);

                if (result == null || result.StatusCode != 200)
                {
                    TempData.AddErrorMessage(result?.Message ?? "Rol atanırken bir hata oluştu.");
                    return RedirectToAction("AdminPanel", "Admin");
                }

                TempData.AddSuccessMessage(result.Message);
                return RedirectToAction("AdminPanel", "Admin");
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage("Bir hata oluştu: " + ex.Message);
                return RedirectToAction("AdminPanel", "Admin");
            }
        }


        [HttpPost]
        public async Task<IActionResult> DeleteRole(string roleName)
        {
            if (roleName == "Admin")
            {
                TempData.AddErrorMessage("Admin rolü silinemez!");
                return RedirectToAction("AdminPanel", "Admin");
            }
            try
            {
                var result = await _httpService.DeleteAsync<object>($"Admin/delete-roles/{roleName}");

                if (result == null || result.StatusCode != 200)
                {
                    TempData.AddErrorMessage($"Status Code: {result?.StatusCode}, Message: {result?.Message ?? "Rol Silinirken bir hata oluştu."}");
                    return RedirectToAction("AdminPanel", "Admin");
                }

                TempData.AddSuccessMessage(result.Message);
                return RedirectToAction("AdminPanel", "Admin");
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage("Bir hata oluştu: " + ex.Message);
                return RedirectToAction("AdminPanel", "Admin");
            }
        }

    }

}
