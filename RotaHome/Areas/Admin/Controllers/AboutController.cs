using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RotaHome.Data;
using RotaHome.Models;

namespace RotaHome.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class AboutController(ApplicationDbContext db, IWebHostEnvironment env) : Controller
{
    [HttpGet("/admin/about")]
    public async Task<IActionResult> Index()
    {
        try
        {
            return View(await db.AboutPageContents.FirstOrDefaultAsync() ?? new AboutPageContent());
        }
        catch
        {
            return View(new AboutPageContent());
        }
    }

    [HttpPost("/admin/about")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(AboutPageContent model, IFormFile? image)
    {
        if (!ModelState.IsValid) return View(model);
        var entity = await db.AboutPageContents.FirstOrDefaultAsync();
        var imagePath = image is not null ? await SaveFile(image) : model.ImagePath;
        if (entity is null)
        {
            model.ImagePath = imagePath;
            db.AboutPageContents.Add(model);
        }
        else
        {
            entity.Title = model.Title;
            entity.Body = model.Body;
            entity.Mission = model.Mission;
            entity.Vision = model.Vision;
            entity.ImagePath = imagePath;
        }
        await db.SaveChangesAsync();
        TempData["Success"] = "Hakkimizda icerigi guncellendi.";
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
