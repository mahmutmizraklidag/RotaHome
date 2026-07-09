using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RotaHome.Data;
using RotaHome.Models;

namespace RotaHome.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class HomeContentController(ApplicationDbContext db) : Controller
{
    [HttpGet("/admin/home-content")]
    public async Task<IActionResult> Index()
    {
        try
        {
            return View(await db.HomePageContents.FirstOrDefaultAsync() ?? new HomePageContent());
        }
        catch
        {
            return View(new HomePageContent());
        }
    }

    [HttpPost("/admin/home-content")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(HomePageContent model)
    {
        if (!ModelState.IsValid) return View(model);
        var entity = await db.HomePageContents.FirstOrDefaultAsync();
        if (entity is null)
        {
            db.HomePageContents.Add(model);
        }
        else
        {
            entity.FeatureTitle = model.FeatureTitle;
            entity.FeatureText = model.FeatureText;
            entity.CtaTitle = model.CtaTitle;
            entity.CtaText = model.CtaText;
        }
        await db.SaveChangesAsync();
        TempData["Success"] = "Anasayfa icerigi guncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
