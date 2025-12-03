WebMVC Projesi

1. Proje Hakkında

Bu proje, AuthApi üzerine inşa edilmiş bir ASP.NET Core MVC Web uygulamasıdır.

Kullanıcıların oturum yönetimi için cookie tabanlı JWT authentication kullanılır.

Kullanıcı ve yönetici rollerine göre rol bazlı erişim yetkisi uygulanır.

Projede kullanıcılar için profil yönetimi ve yöneticiler için yönetici paneli bulunmaktadır.

2. Temel Özellikler

Oturum Yönetimi: Cookie üzerinden saklanan JWT ile kullanıcı oturumları yönetilir.

Rol Bazlı Yetkilendirme: Kullanıcılar User veya Admin rollerine göre farklı sayfalara erişebilir.

Profil Yönetimi: Kullanıcılar kendi bilgilerini görüntüleyebilir ve güncelleyebilir.

Yönetici Paneli: Admin kullanıcıları tüm kullanıcıları görüntüleyebilir, rollerini değiştirebilir ve diğer yönetim işlemlerini yapabilir.

3. Kullanılan Teknolojiler

ASP.NET Core MVC 9

JWT Authentication (Cookie Based)

Role-Based Authorization (User, Admin)

Entity Framework Core ile veritabanı işlemleri

Bootstrap / Razor Pages ile ön yüz geliştirme
