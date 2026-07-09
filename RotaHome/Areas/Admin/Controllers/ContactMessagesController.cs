using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RotaHome.Data;

namespace RotaHome.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class ContactMessagesController(ApplicationDbContext db) : Controller
{
    [HttpGet("/admin/contact-messages")]
    public async Task<IActionResult> Index()
    {
        try
        {
            return View(await db.ContactMessages.OrderByDescending(x => x.CreatedAt).ToListAsync());
        }
        catch
        {
            TempData["Success"] = "Veritabanı bağlantısı kurulamadı; mesaj listesi geçici olarak boş gösteriliyor.";
            return View(new List<RotaHome.Models.ContactMessage>());
        }
    }

    [HttpGet("/admin/contact-messages/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var message = await db.ContactMessages.FindAsync(id);
        if (message is null) return NotFound();
        return View(message);
    }

    [HttpPost("/admin/contact-messages/toggle/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var message = await db.ContactMessages.FindAsync(id);
        if (message is null) return NotFound();
        message.IsRead = !message.IsRead;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/contact-messages/delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var message = await db.ContactMessages.FindAsync(id);
        if (message is null) return NotFound();
        db.ContactMessages.Remove(message);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
