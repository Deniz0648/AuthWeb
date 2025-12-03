using System.ComponentModel.DataAnnotations;

namespace AuthWeb.Models.AuthModels
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Kullanıcı adı gereklidir.")]
        public string? UserName { get; set; }

        [Required(ErrorMessage = "Şifre gereklidir.")]
        public string? Password { get; set; }
    }
}
