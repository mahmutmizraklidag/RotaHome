using System.ComponentModel.DataAnnotations;

namespace RotaHome.Models;

public class SiteSetting
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string SiteTitle { get; set; } = "Rota Home";

    [Required, StringLength(180)]
    public string MetaDescription { get; set; } = "İzmir'in En Büyük Mobilya Mağazası Rota Home ile yaşam alanlarınız için premium mobilya galerilerini inceleyin.";

    [Required, StringLength(160)]
    public string MainMessage { get; set; } = "İzmir'in En Büyük Mobilya Mağazası";

    [StringLength(250)]
    public string? LogoText { get; set; } = "Rota Home";

    [StringLength(250)]
    public string? LogoPath { get; set; } = "/theme/assets/images/logo.png";

    [StringLength(250)]
    public string? FacebookUrl { get; set; }

    [StringLength(250)]
    public string? InstagramUrl { get; set; }
}
