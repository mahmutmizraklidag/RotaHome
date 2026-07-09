using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RotaHome.Data;
using RotaHome.Models;

namespace RotaHome.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class ProductsController(ApplicationDbContext db, IWebHostEnvironment env) : Controller
{
    [HttpGet("/admin/products")]
    public async Task<IActionResult> Index()
    {
        try
        {
            var items = await db.GalleryItems
                .Include(x => x.Category)
                .OrderBy(x => x.SortOrder)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
            return View(items);
        }
        catch
        {
            TempData["Success"] = "Veritabanı bağlantısı kurulamadı; galeri listesi geçici olarak boş gösteriliyor.";
            return View(new List<GalleryItem>());
        }
    }

    [HttpGet("/admin/products/create")]
    public async Task<IActionResult> Create()
    {
        await PopulateCategories();
        return View("Edit", new GalleryItem { IsActive = true });
    }

    [HttpGet("/admin/products/edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.GalleryItems.FindAsync(id);
        await PopulateCategories();
        return item is null ? NotFound() : View(item);
    }

    [HttpPost("/admin/products/save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(GalleryItem model, IFormFile? image)
    {
        if (image is not null)
        {
            ModelState.Remove(nameof(model.ImagePath));
        }

        if (image is null && model.Id == 0)
        {
            ModelState.AddModelError(nameof(model.ImagePath), "Gorsel yukleyin.");
        }

        if (!await db.Categories.AnyAsync(x => x.Id == model.CategoryId && x.IsActive))
        {
            ModelState.AddModelError(nameof(model.CategoryId), "Gecerli bir kategori secin.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateCategories();
            return View("Edit", model);
        }

        var imagePath = image is not null ? await SaveFile(image) : model.ImagePath;
        if (model.Id == 0)
        {
            model.ImagePath = imagePath;
            db.GalleryItems.Add(model);
        }
        else
        {
            var entity = await db.GalleryItems.FindAsync(model.Id);
            if (entity is null) return NotFound();
            entity.Title = model.Title;
            entity.CategoryId = model.CategoryId;
            entity.Description = model.Description;
            entity.SortOrder = model.SortOrder;
            entity.IsActive = model.IsActive;
            entity.ImagePath = imagePath;
        }

        await db.SaveChangesAsync();
        TempData["Success"] = "Galeri kaydi kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/products/toggle/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var item = await db.GalleryItems.FindAsync(id);
        if (item is null) return NotFound();
        item.IsActive = !item.IsActive;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/products/delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.GalleryItems.FindAsync(id);
        if (item is null) return NotFound();
        db.GalleryItems.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SaveFile(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var path = Path.Combine(env.WebRootPath, "uploads", fileName);
        await using var stream = System.IO.File.Create(path);
        await file.CopyToAsync(stream);
        return $"/uploads/{fileName}";
    }

    private async Task PopulateCategories()
    {
        ViewBag.Categories = await db.Categories.AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .Select(x => new SelectListItem(x.Name, x.Id.ToString()))
            .ToListAsync();
    }
}
