using AuthWeb.Models.AuthModels;
using AuthWeb.Models.ProfileModels;

namespace AuthWeb.Models.AdminModels
{
    public class AdminViewModel
    {
        public List<RoleViewModel> Roles { get; set; }= [];
        public List<AllPeopleViewModel> People { get; set; } = [];
        public UpdateProfileViewModel UpdateProfile { get; set; } = new UpdateProfileViewModel();
        public RegisterViewModel RegisterModel { get; set; } = new RegisterViewModel();
    }
}
