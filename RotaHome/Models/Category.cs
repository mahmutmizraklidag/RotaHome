using System.ComponentModel.DataAnnotations;

namespace RotaHome.Models;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<GalleryItem> GalleryItems { get; set; } = [];
}
