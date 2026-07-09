using System.ComponentModel.DataAnnotations;

namespace RotaHome.Models.ViewModels;

public class LayoutInfo
{
    public SiteSetting SiteSetting { get; set; } = new();
    public ContactInfo ContactInfo { get; set; } = new();
}

public class HomePageViewModel
{
    public SiteSetting SiteSetting { get; set; } = new();
    public HomePageContent Content { get; set; } = new();
    public IReadOnlyList<HomeSlider> Sliders { get; set; } = [];
    public IReadOnlyList<GalleryItem> FeaturedGallery { get; set; } = [];
}

public class AboutPageViewModel
{
    public SiteSetting SiteSetting { get; set; } = new();
    public AboutPageContent Content { get; set; } = new();
}

public class ProductsPageViewModel
{
    public SiteSetting SiteSetting { get; set; } = new();
    public IReadOnlyList<GalleryItem> Items { get; set; } = [];
    public IReadOnlyList<string> Categories { get; set; } = [];
}

public class ContactPageViewModel
{
    public SiteSetting SiteSetting { get; set; } = new();
    public ContactInfo ContactInfo { get; set; } = new();
    public ContactFormViewModel Form { get; set; } = new();
}

public class ContactFormViewModel
{
    [Required(ErrorMessage = "Ad soyad alani zorunludur."), StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon alani zorunludur."), Phone(ErrorMessage = "Gecerli bir telefon girin."), StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta alani zorunludur."), EmailAddress(ErrorMessage = "Gecerli bir e-posta girin."), StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mesaj alani zorunludur."), StringLength(1500, ErrorMessage = "Mesaj 1500 karakteri gecemez.")]
    public string Message { get; set; } = string.Empty;

    public string SecurityQuestion { get; set; } = string.Empty;

    public string SecurityToken { get; set; } = string.Empty;

    [Required(ErrorMessage = "Guvenlik sorusunu yanitlayin.")]
    public string SecurityAnswer { get; set; } = string.Empty;
}

public class LoginViewModel
{
    [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sifre zorunludur."), DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

public class AdminUserCreateViewModel
{
    [Required(ErrorMessage = "Ad soyad zorunludur."), StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur."), MinLength(8, ErrorMessage = "Şifre en az 8 karakter olmalıdır."), DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
