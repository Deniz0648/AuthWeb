namespace AuthWeb.Models
{
    public class TokenClaimsModel
    {
        public string UserId { get; set; } = string.Empty; // Kullanıcı ID'si   
        public string UserName { get; set; } = string.Empty; // Kullanıcı adı
        public string FullName { get; set; } = string.Empty; // Kullanıcı adı ve soyadı
        public string EmployeeNumber { get; set; } = string.Empty; // Personel numarası
        public string Unit { get; set; } = string.Empty; // Kullanıcının bağlı olduğu birim
        public string Title { get; set; } = string.Empty; // Kullanıcının unvanı
        public List<string> Roles { get; set; } = []; // Kullanıcının rolleri
        public DateTime Expiration { get; set; } = DateTime.UtcNow; // Token'ın geçerlilik süresi
    }
}
