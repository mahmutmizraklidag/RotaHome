using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RotaHome.Data;
using RotaHome.Models;

namespace RotaHome.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class ContactInfoController(ApplicationDbContext db) : Controller
{
    [HttpGet("/admin/contact-info")]
    public async Task<IActionResult> Index()
    {
        try
        {
            return View(await db.ContactInfos.FirstOrDefaultAsync() ?? new ContactInfo());
        }
        catch
        {
            return View(new ContactInfo());
        }
    }

    [HttpPost("/admin/contact-info")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactInfo model)
    {
        if (!ModelState.IsValid) return View(model);
        var entity = await db.ContactInfos.FirstOrDefaultAsync();
        if (entity is null) db.ContactInfos.Add(model);
        else
        {
            entity.Address = model.Address;
            entity.Phone = model.Phone;
            entity.Email = model.Email;
            entity.WorkingHours = model.WorkingHours;
            entity.MapEmbedUrl = model.MapEmbedUrl;
        }
        await db.SaveChangesAsync();
        TempData["Success"] = "Iletisim bilgileri guncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
