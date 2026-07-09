using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RotaHome.Data;
using RotaHome.Models;

namespace RotaHome.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class SiteSettingsController(ApplicationDbContext db, IWebHostEnvironment env) : Controller
{
    [HttpGet("/admin/site-settings")]
    public async Task<IActionResult> Index()
    {
        try
        {
            return View(await db.SiteSettings.FirstOrDefaultAsync() ?? new SiteSetting());
        }
        catch
        {
            return View(new SiteSetting());
        }
    }

    [HttpPost("/admin/site-settings")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SiteSetting model, IFormFile? logo)
    {
        if (logo is not null)
        {
            ModelState.Remove(nameof(model.LogoPath));
        }

        if (!ModelState.IsValid) return View(model);
        var logoPath = logo is not null ? await SaveFile(logo) : model.LogoPath;

        var entity = await db.SiteSettings.FirstOrDefaultAsync();
        if (entity is null)
        {
            model.LogoPath = logoPath;
            db.SiteSettings.Add(model);
        }
        else
        {
            entity.SiteTitle = model.SiteTitle;
            entity.MetaDescription = model.MetaDescription;
            entity.MainMessage = model.MainMessage;
            entity.LogoText = model.LogoText;
            entity.LogoPath = logoPath;
            entity.FacebookUrl = model.FacebookUrl;
            entity.InstagramUrl = model.InstagramUrl;
        }
        await db.SaveChangesAsync();
        TempData["Success"] = "Site ayarlari guncellendi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SaveFile(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var uploadPath = Path.Combine(env.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadPath);
        var path = Path.Combine(uploadPath, fileName);
        await using var stream = System.IO.File.Create(path);
        await file.CopyToAsync(stream);
        return $"/uploads/{fileName}";
    }
}
