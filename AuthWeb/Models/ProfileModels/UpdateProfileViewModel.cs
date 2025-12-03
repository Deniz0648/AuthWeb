namespace AuthWeb.Models.ProfileModels
{
    public class UpdateProfileViewModel
    {
        public IFormFile? ProfilePicture { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string EmployeeNumber { get; set; } = string.Empty;
        public string ExtensionNumber { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

        // Profil güncelleme için boş alanları kontrol etme ve string.Empty olarak ayarlama
        public void NormalizeEmptyFields()
        {
            FullName = string.IsNullOrWhiteSpace(FullName) ? string.Empty : FullName;
            EmployeeNumber = string.IsNullOrWhiteSpace(EmployeeNumber) ? string.Empty : EmployeeNumber;
            ExtensionNumber = string.IsNullOrWhiteSpace(ExtensionNumber) ? string.Empty : ExtensionNumber;
            Location = string.IsNullOrWhiteSpace(Location) ? string.Empty : Location;
            Unit = string.IsNullOrWhiteSpace(Unit) ? string.Empty : Unit;
            Title = string.IsNullOrWhiteSpace(Title) ? string.Empty : Title;
        }

        // Profil resminin doğrulaması
        public bool IsProfilePictureValid(out string errorMessage)
        {
            errorMessage = string.Empty;

            // Eğer profil resmi yoksa, geçerli kabul edebiliriz, çünkü null gönderilecek
            if (ProfilePicture == null)
            {
                return true;
            }

            // Eğer resim varsa, kontrol işlemleri yapılacak
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(ProfilePicture.FileName).ToLower();

            if (!allowedExtensions.Contains(fileExtension))
            {
                errorMessage = "Geçersiz dosya türü. Lütfen JPG veya PNG formatında bir resim yükleyin.";
                return false;
            }

            const long maxFileSize = 2 * 1024 * 1024; // 2MB
            if (ProfilePicture.Length > maxFileSize)
            {
                errorMessage = "Dosya boyutu 2MB'ı geçemez.";
                return false;
            }

            return true;
        }

    }

}
