namespace AuthWeb.Models.ProfileModels
{
    public class ProfileViewModel
    {
        // Görüntüleme için kullanılan model
        public MyProfileViewModel MyProfile { get; set; } = new MyProfileViewModel();

        // Güncelleme için kullanılan model
        public UpdateProfileViewModel UpdateProfile { get; set; } = new UpdateProfileViewModel();
        public ChangePasswordViewModel ChangePassword { get; internal set; } = new ChangePasswordViewModel();
    }
}
