using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RotaHome.Data;
using RotaHome.Models;
using RotaHome.Models.ViewModels;

namespace RotaHome.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class UsersController(ApplicationDbContext db) : Controller
{
    [HttpGet("/admin/users")]
    public async Task<IActionResult> Index()
    {
        try
        {
            return View(await db.AdminUsers.OrderBy(x => x.FullName).ToListAsync());
        }
        catch
        {
            TempData["Success"] = "Veritabanı bağlantısı kurulamadı; admin kullanıcı listesi geçici olarak boş gösteriliyor.";
            return View(new List<AdminUser>());
        }
    }

    [HttpGet("/admin/users/create")]
    public IActionResult Create() => View(new AdminUserCreateViewModel());

    [HttpPost("/admin/users/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminUserCreateViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        if (await db.AdminUsers.AnyAsync(x => x.Email == model.Email))
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta ile kayıtlı admin kullanıcısı var.");
            return View(model);
        }

        var admin = new AdminUser
        {
            FullName = model.FullName,
            Email = model.Email,
            IsActive = true
        };
        admin.PasswordHash = new PasswordHasher<AdminUser>().HashPassword(admin, model.Password);

        db.AdminUsers.Add(admin);
        await db.SaveChangesAsync();
        TempData["Success"] = "Admin kullanıcısı eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/users/toggle/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var admin = await db.AdminUsers.FindAsync(id);
        if (admin is null) return NotFound();
        admin.IsActive = !admin.IsActive;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
