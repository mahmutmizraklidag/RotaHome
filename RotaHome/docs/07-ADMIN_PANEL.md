# Admin Panel Gereksinimleri

Bu projede kullanıcıya açık kurumsal web sitesine ek olarak bir admin panel olacaktır.

Admin panel üzerinden site içerikleri yönetilebilir olmalıdır.

Site satış amaçlı olmayacaktır. Bu nedenle admin panelde sipariş, ödeme, sepet, stok veya müşteri üyeliği gibi e-ticaret yapıları olmayacaktır.

## Admin Panel Amacı

Admin panelin amacı şu içerikleri kolayca yönetmektir:

- Anasayfa içerikleri
- Hakkımızda sayfası içeriği
- Ürün galerisi
- İletişim bilgileri
- Site ayarları
- Kullanıcı girişi / admin kullanıcı yönetimi

## Admin Panel URL Yapısı

Admin panel için Area kullanılmalıdır.

Önerilen yapı:

```txt
/Areas/Admin
    /Controllers
        HomeController.cs
        AuthController.cs
        ProductsController.cs
        AboutController.cs
        SiteSettingsController.cs
        ContactInfoController.cs

    /Views
        /Home
            Index.cshtml
        /Auth
            Login.cshtml
        /Products
            Index.cshtml
            Create.cshtml
            Edit.cshtml
        /About
            Index.cshtml
             Create.cshtml
            Edit.cshtml
        /SiteSettings
            Index.cshtml
             Create.cshtml
            Edit.cshtml
        /ContactInfo
            Index.cshtml
            Edit.cshtml
        /Shared
            _AdminLayout.cshtml
            _AdminSidebar.cshtml
            _AdminNavbar.cshtml