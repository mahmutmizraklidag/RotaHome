using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RotaHome.Data;

namespace RotaHome.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class HomeController(ApplicationDbContext db) : Controller
{
    [HttpGet("/admin")]
    public async Task<IActionResult> Index()
    {
        try
        {
            ViewBag.GalleryCount = await db.GalleryItems.CountAsync();
            ViewBag.ActiveGalleryCount = await db.GalleryItems.CountAsync(x => x.IsActive);
            ViewBag.UnreadMessages = await db.ContactMessages.CountAsync(x => !x.IsRead);
            ViewBag.TotalMessages = await db.ContactMessages.CountAsync();
        }
        catch
        {
            ViewBag.GalleryCount = 0;
            ViewBag.ActiveGalleryCount = 0;
            ViewBag.UnreadMessages = 0;
            ViewBag.TotalMessages = 0;
            TempData["Success"] = "Veritabanı bağlantısı kurulamadı; panel varsayılan modda açıldı.";
        }
        return View();
    }
}
