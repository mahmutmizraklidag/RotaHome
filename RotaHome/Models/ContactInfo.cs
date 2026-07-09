using System.ComponentModel.DataAnnotations;

namespace RotaHome.Models;

public class ContactInfo
{
    public int Id { get; set; }

    [Required, StringLength(250)]
    public string Address { get; set; } = "İzmir, Türkiye";

    [Required, StringLength(30)]
    public string Phone { get; set; } = "+90 232 000 00 00";

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "info@rotahome.com";

    [Required, StringLength(160)]
    public string WorkingHours { get; set; } = "Hafta içi ve Cumartesi 09.00 - 19.00";

    [StringLength(1000)]
    public string MapEmbedUrl { get; set; } = "https://www.google.com/maps?q=Izmir&output=embed";
}
