using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RotaHome.Data;
using RotaHome.Models;

namespace RotaHome.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class CategoriesController(ApplicationDbContext db) : Controller
{
    [HttpGet("/admin/categories")]
    public async Task<IActionResult> Index()
    {
        var categories = await db.Categories
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .ToListAsync();

        return View(categories);
    }

    [HttpGet("/admin/categories/create")]
    public IActionResult Create() => View("Edit", new Category { IsActive = true });

    [HttpGet("/admin/categories/edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await db.Categories.FindAsync(id);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost("/admin/categories/save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Category model)
    {
        model.Name = model.Name.Trim();

        if (await db.Categories.AnyAsync(x => x.Id != model.Id && x.Name == model.Name))
        {
            ModelState.AddModelError(nameof(model.Name), "Bu kategori zaten mevcut.");
        }

        if (!ModelState.IsValid) return View("Edit", model);

        if (model.Id == 0)
        {
            db.Categories.Add(model);
        }
        else
        {
            var entity = await db.Categories.FindAsync(model.Id);
            if (entity is null) return NotFound();
            entity.Name = model.Name;
            entity.SortOrder = model.SortOrder;
            entity.IsActive = model.IsActive;
        }

        await db.SaveChangesAsync();
        TempData["Success"] = "Kategori kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/categories/delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await db.Categories
            .Include(x => x.GalleryItems)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (category is null) return NotFound();

        if (category.GalleryItems.Count > 0)
        {
            TempData["Success"] = "Bu kategori galeri kayitlarinda kullanildigi icin silinemez.";
            return RedirectToAction(nameof(Index));
        }

        db.Categories.Remove(category);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
