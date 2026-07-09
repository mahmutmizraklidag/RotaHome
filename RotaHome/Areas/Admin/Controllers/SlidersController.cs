using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RotaHome.Data;
using RotaHome.Models;

namespace RotaHome.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class SlidersController(ApplicationDbContext db, IWebHostEnvironment env) : Controller
{
    [HttpGet("/admin/sliders")]
    public async Task<IActionResult> Index()
    {
        var sliders = await db.HomeSliders
            .OrderBy(x => x.SortOrder)
            .ThenByDescending(x => x.Id)
            .ToListAsync();

        return View(sliders);
    }

    [HttpGet("/admin/sliders/create")]
    public IActionResult Create() => View("Edit", new HomeSlider { IsActive = true });

    [HttpGet("/admin/sliders/edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var slider = await db.HomeSliders.FindAsync(id);
        return slider is null ? NotFound() : View(slider);
    }

    [HttpPost("/admin/sliders/save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(HomeSlider model, IFormFile? image)
    {
        if (image is not null)
        {
            ModelState.Remove(nameof(model.ImagePath));
        }

        if (image is null && model.Id == 0)
        {
            ModelState.AddModelError(nameof(model.ImagePath), "Gorsel yukleyin.");
        }

        if (!ModelState.IsValid) return View("Edit", model);

        var imagePath = image is not null ? await SaveFile(image) : model.ImagePath;
        if (model.Id == 0)
        {
            model.ImagePath = imagePath;
            db.HomeSliders.Add(model);
        }
        else
        {
            var entity = await db.HomeSliders.FindAsync(model.Id);
            if (entity is null) return NotFound();
            entity.Eyebrow = model.Eyebrow;
            entity.Title = model.Title;
            entity.Subtitle = model.Subtitle;
            entity.ButtonText = model.ButtonText;
            entity.ButtonUrl = model.ButtonUrl;
            entity.ImagePath = imagePath;
            entity.SortOrder = model.SortOrder;
            entity.IsActive = model.IsActive;
        }

        await db.SaveChangesAsync();
        TempData["Success"] = "Slider kaydi kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/sliders/toggle/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var slider = await db.HomeSliders.FindAsync(id);
        if (slider is null) return NotFound();
        slider.IsActive = !slider.IsActive;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/sliders/delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var slider = await db.HomeSliders.FindAsync(id);
        if (slider is null) return NotFound();
        db.HomeSliders.Remove(slider);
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
}
