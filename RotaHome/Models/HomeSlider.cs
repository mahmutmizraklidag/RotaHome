using System.ComponentModel.DataAnnotations;

namespace RotaHome.Models;

public class HomeSlider
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Eyebrow { get; set; } = string.Empty;

    [Required, StringLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(400)]
    public string Subtitle { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string ButtonText { get; set; } = "Detaylari Incele";

    [Required, StringLength(250)]
    public string ButtonUrl { get; set; } = "/";

    [Required, StringLength(250)]
    public string ImagePath { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
