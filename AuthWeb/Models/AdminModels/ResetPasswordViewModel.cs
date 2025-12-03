using System.ComponentModel.DataAnnotations;

namespace AuthWeb.Models.AdminModels
{
    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage = "Yeni şifre gereklidir.")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni şifre onayı gereklidir.")]
        [Compare("NewPassword", ErrorMessage = "Yeni şifre ve onay şifresi uyuşmuyor.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
