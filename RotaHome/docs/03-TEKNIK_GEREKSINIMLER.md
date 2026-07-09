# Teknik Gereksinimler

Bu proje ASP.NET Core MVC ile geliştirilecektir.

## Teknoloji

- ASP.NET Core MVC
- Razor View Engine
- Entity Framework Core kullanılabilir
- SQL Server bağlantısı `appsettings.json` içindeki connection string üzerinden alınmalıdır
- Bootstrap veya tema içerisindeki CSS framework kullanılabilir
- Tema klasöründeki HTML, CSS, JS ve görseller projeye uyarlanmalıdır. burdaki css, js ve görseller `wwwroot` altına taşınmalıdır.
- temada kullanılmak istenen sectionlar ilgili sayfalara taşınmalaıdır. Gereksiz demo içerikleri ve kullanılmayan alanlar alınmamalıdır.
- header ve footer alanları `_Layout.cshtml`, `_Navbar.cshtml` ve `_Footer.cshtml` yapısına bölünmelidir ve dinamik olmalıdır.

## Proje Yapısı

Standart ASP.NET Core MVC yapısı kullanılmalıdır.

Önerilen yapı:

```txt
/Controllers
    HomeController.cs

/Models
    ContactFormViewModel.cs
    ProductGalleryItem.cs

/Views
    /Home
        Index.cshtml
        About.cshtml
        Products.cshtml
        Contact.cshtml
    /Shared
        _Layout.cshtml
        _Navbar.cshtml
        _Footer.cshtml

/wwwroot
    /assets
    /css
    /js
    /images