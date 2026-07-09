using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RotaHome.Data;
using RotaHome.Models;
using RotaHome.Models.ViewModels;
using System.Diagnostics;

namespace RotaHome.Controllers
{
    public class HomeController(ApplicationDbContext db, IDataProtectionProvider dataProtectionProvider) : Controller
    {
        private readonly IDataProtector contactQuestionProtector = dataProtectionProvider.CreateProtector("RotaHome.Contact.Question.v1");

        [HttpGet("/")]
        public async Task<IActionResult> Index()
        {
            try
            {
                var model = new HomePageViewModel
                {
                    SiteSetting = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync() ?? new(),
                    Content = await db.HomePageContents.AsNoTracking().FirstOrDefaultAsync() ?? new(),
                    Sliders = await db.HomeSliders.AsNoTracking()
                        .Where(x => x.IsActive)
                        .OrderBy(x => x.SortOrder)
                        .ThenBy(x => x.Id)
                        .ToListAsync(),
                    FeaturedGallery = await db.GalleryItems.AsNoTracking()
                        .Include(x => x.Category)
                        .Where(x => x.IsActive)
                        .OrderBy(x => x.SortOrder)
                        .Take(6)
                        .ToListAsync()
                };

                return View(model);
            }
            catch
            {
                return View(new HomePageViewModel { Sliders = FallbackSliders(), FeaturedGallery = FallbackGallery() });
            }
        }

        [HttpGet("/hakkimizda")]
        public async Task<IActionResult> About()
        {
            try
            {
                var model = new AboutPageViewModel
                {
                    SiteSetting = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync() ?? new(),
                    Content = await db.AboutPageContents.AsNoTracking().FirstOrDefaultAsync() ?? new()
                };

                return View(model);
            }
            catch
            {
                return View(new AboutPageViewModel());
            }
        }

        [HttpGet("/urunlerimiz")]
        public async Task<IActionResult> Products()
        {
            try
            {
                var items = await db.GalleryItems.AsNoTracking()
                    .Include(x => x.Category)
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.SortOrder)
                    .ToListAsync();

                var model = new ProductsPageViewModel
                {
                    SiteSetting = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync() ?? new(),
                    Items = items,
                    Categories = items
                        .Select(x => x.Category?.Name)
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Distinct()
                        .OrderBy(x => x)
                        .ToList()!
                };

                return View(model);
            }
            catch
            {
                var items = FallbackGallery();
                return View(new ProductsPageViewModel
                {
                Items = items,
                Categories = items.Select(x => x.Category?.Name ?? string.Empty).Distinct().OrderBy(x => x).ToList()
                });
            }
        }

        [HttpGet("/iletisim")]
        public async Task<IActionResult> Contact()
        {
            var model = await CreateContactPageModelAsync();
            SetContactSecurityQuestion(model);
            return View(model);
        }

        [HttpPost("/iletisim")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactPageViewModel model)
        {
            await FillContactPageDataAsync(model);
            ValidateContactSecurityQuestion(model);

            if (!ModelState.IsValid)
            {
                SetContactSecurityQuestion(model, resetAnswerState: false);
                if (IsAjaxRequest())
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Lutfen formdaki hatalari duzeltin.",
                        errors = ModelStateErrors(),
                        securityQuestion = model.Form.SecurityQuestion,
                        securityToken = model.Form.SecurityToken
                    });
                }

                return View(model);
            }

            try
            {
                db.ContactMessages.Add(new ContactMessage
                {
                    FullName = model.Form.FullName,
                    Phone = model.Form.Phone,
                    Email = model.Form.Email,
                    Message = model.Form.Message
                });
                await db.SaveChangesAsync();
                const string successMessage = "Mesajiniz basariyla alindi. En kisa surede sizinle iletisime gececegiz.";
                SetContactSecurityQuestion(model);

                if (IsAjaxRequest())
                {
                    return Json(new
                    {
                        success = true,
                        message = successMessage,
                        securityQuestion = model.Form.SecurityQuestion,
                        securityToken = model.Form.SecurityToken
                    });
                }

                TempData["Success"] = successMessage;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Contact message save failed: {ex.Message}");
                const string errorMessage = "Mesaj kaydedilemedi. Veritabani baglantisini kontrol edin.";
                ModelState.AddModelError(string.Empty, errorMessage);
                SetContactSecurityQuestion(model);

                if (IsAjaxRequest())
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new
                    {
                        success = false,
                        message = errorMessage,
                        errors = ModelStateErrors(),
                        securityQuestion = model.Form.SecurityQuestion,
                        securityToken = model.Form.SecurityToken
                    });
                }

                return View(model);
            }

            return RedirectToAction(nameof(Contact));
        }

        private async Task<ContactPageViewModel> CreateContactPageModelAsync()
        {
            var model = new ContactPageViewModel();
            await FillContactPageDataAsync(model);
            return model;
        }

        private async Task FillContactPageDataAsync(ContactPageViewModel model)
        {
            try
            {
                model.SiteSetting = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync() ?? new();
                model.ContactInfo = await db.ContactInfos.AsNoTracking().FirstOrDefaultAsync() ?? new();
            }
            catch
            {
                model.SiteSetting = new();
                model.ContactInfo = new();
            }
        }

        private void SetContactSecurityQuestion(ContactPageViewModel model, bool resetAnswerState = true)
        {
            var left = Random.Shared.Next(2, 10);
            var right = Random.Shared.Next(1, 9);
            var answer = (left + right).ToString();

            model.Form.SecurityQuestion = $"{left} + {right} kac eder?";
            model.Form.SecurityToken = contactQuestionProtector.Protect(answer);
            model.Form.SecurityAnswer = string.Empty;

            if (resetAnswerState)
            {
                ModelState.Remove("Form.SecurityAnswer");
            }

            ModelState.Remove("Form.SecurityQuestion");
            ModelState.Remove("Form.SecurityToken");
        }

        private void ValidateContactSecurityQuestion(ContactPageViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Form.SecurityToken))
            {
                ModelState.AddModelError("Form.SecurityAnswer", "Guvenlik sorusu dogrulanamadi.");
                return;
            }

            try
            {
                var expectedAnswer = contactQuestionProtector.Unprotect(model.Form.SecurityToken);
                if (!string.Equals(expectedAnswer, model.Form.SecurityAnswer?.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError("Form.SecurityAnswer", "Guvenlik sorusunun cevabi hatali.");
                }
            }
            catch
            {
                ModelState.AddModelError("Form.SecurityAnswer", "Guvenlik sorusu dogrulanamadi.");
            }
        }

        private bool IsAjaxRequest() =>
            string.Equals(Request.Headers.XRequestedWith, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);

        private Dictionary<string, string[]> ModelStateErrors() =>
            ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors.Select(error => error.ErrorMessage).ToArray());

        private static List<GalleryItem> FallbackGallery() =>
        [
            new() { Title = "Modern Salon Takimi", Category = new Category { Name = "Salon" }, ImagePath = "/theme/assets/images/shop/shop-1.jpg", SortOrder = 1 },
            new() { Title = "Yemek Odasi Koleksiyonu", Category = new Category { Name = "Yemek Odasi" }, ImagePath = "/theme/assets/images/shop/shop-2.jpg", SortOrder = 2 },
            new() { Title = "Yatak Odasi Tasarimi", Category = new Category { Name = "Yatak Odasi" }, ImagePath = "/theme/assets/images/shop/shop-3.jpg", SortOrder = 3 },
            new() { Title = "Konforlu Koltuk Grubu", Category = new Category { Name = "Koltuk" }, ImagePath = "/theme/assets/images/shop/shop-4.jpg", SortOrder = 4 },
            new() { Title = "Tamamlayici Dekorasyon", Category = new Category { Name = "Dekorasyon" }, ImagePath = "/theme/assets/images/portfolio/masonary-1.jpg", SortOrder = 5 },
            new() { Title = "Premium Yasam Alani", Category = new Category { Name = "Salon" }, ImagePath = "/theme/assets/images/portfolio/masonary-2.jpg", SortOrder = 6 }
        ];

        private static List<HomeSlider> FallbackSliders() =>
        [
            new()
            {
                Eyebrow = "Izmir Mobilya Showroom",
                Title = "Izmir'in En Buyuk Mobilya Magazasi",
                Subtitle = "Genis urun yelpazemiz, sik tasarimlarimiz ve kaliteli mobilya seceneklerimizle yasam alanlariniza deger katiyoruz.",
                ButtonText = "Galeriyi Incele",
                ButtonUrl = "/urunlerimiz",
                ImagePath = "/theme/assets/images/slider/hero-Img-1.png",
                SortOrder = 1
            },
            new()
            {
                Eyebrow = "Yasam Alanlari Icin Secki",
                Title = "Mobilyada guven, kalite ve genis secenek",
                Subtitle = "Salon, yemek odasi, yatak odasi ve tamamlayici dekorasyon urunlerini tek cati altinda kesfedin.",
                ButtonText = "Bize Ulasin",
                ButtonUrl = "/iletisim",
                ImagePath = "/theme/assets/images/slider/hero-Img-2.png",
                SortOrder = 2
            }
        ];

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
