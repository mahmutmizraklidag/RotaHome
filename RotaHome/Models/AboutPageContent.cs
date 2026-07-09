using System.ComponentModel.DataAnnotations;

namespace RotaHome.Models;

public class AboutPageContent
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = "İzmir'in En Büyük Mobilya Mağazası";

    [Required, StringLength(1200)]
    public string Body { get; set; } = "Rota Home, İzmir'de mobilya alışverişini kurumsal hizmet anlayışı, geniş showroom deneyimi ve kaliteli ürün seçenekleriyle bir araya getirir. Farklı yaşam tarzlarına uygun mobilya koleksiyonlarımızı sade, güven veren ve premium bir mağaza deneyimiyle sunarız.";

    [Required, StringLength(500)]
    public string Mission { get; set; } = "Müşterilerimizin yaşam alanlarına uzun ömürlü, estetik ve işlevsel mobilya çözümleri kazandırmak.";

    [Required, StringLength(500)]
    public string Vision { get; set; } = "İzmir'de mobilya denince akla gelen en güvenilir, en kapsamlı ve en kaliteli mağaza deneyimini sunmak.";

    [StringLength(250)]
    public string ImagePath { get; set; } = "/theme/assets/images/about/about-6.jpg";
}
