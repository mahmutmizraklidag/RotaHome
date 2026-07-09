using System.ComponentModel.DataAnnotations;

namespace RotaHome.Models;

public class GalleryItem
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Kategori secin.")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [Required, StringLength(250)]
    public string ImagePath { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
