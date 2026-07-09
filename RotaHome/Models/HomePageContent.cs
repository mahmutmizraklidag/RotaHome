using System.ComponentModel.DataAnnotations;

namespace RotaHome.Models;

public class HomePageContent
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string HeroTitle { get; set; } = "İzmir'in En Büyük Mobilya Mağazası";

    [Required, StringLength(300)]
    public string HeroSubtitle { get; set; } = "Geniş ürün yelpazemiz, şık tasarımlarımız ve kaliteli mobilya seçeneklerimizle yaşam alanlarınıza değer katıyoruz.";

    [StringLength(250)]
    public string HeroImagePath { get; set; } = "/theme/assets/images/slider/hero-Img-1.png";

    [Required, StringLength(120)]
    public string FeatureTitle { get; set; } = "Mobilyada güven, kalite ve geniş seçenek";

    [Required, StringLength(700)]
    public string FeatureText { get; set; } = "Rota Home, İzmir'de salon, yatak odası, yemek odası ve tamamlayıcı dekorasyon ürünlerini tek çatı altında sunan kurumsal bir mobilya mağazasıdır.";

    [Required, StringLength(180)]
    public string CtaTitle { get; set; } = "İzmir'in En Büyük Mobilya Mağazası'nı ziyaret edin";

    [Required, StringLength(300)]
    public string CtaText { get; set; } = "Yaşam alanınız için doğru stili birlikte seçmek ve galerimizi yakından görmek için bizimle iletişime geçin.";
}
