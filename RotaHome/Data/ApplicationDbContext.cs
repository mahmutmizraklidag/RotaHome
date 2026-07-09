using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RotaHome.Models;

namespace RotaHome.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
    public DbSet<HomePageContent> HomePageContents => Set<HomePageContent>();
    public DbSet<HomeSlider> HomeSliders => Set<HomeSlider>();
    public DbSet<AboutPageContent> AboutPageContents => Set<AboutPageContent>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<GalleryItem> GalleryItems => Set<GalleryItem>();
    public DbSet<ContactInfo> ContactInfos => Set<ContactInfo>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AdminUser>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<HomeSlider>().HasIndex(x => x.SortOrder);
        modelBuilder.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Category>().HasIndex(x => x.SortOrder);
        modelBuilder.Entity<GalleryItem>()
            .HasOne(x => x.Category)
            .WithMany(x => x.GalleryItems)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<GalleryItem>().HasIndex(x => x.SortOrder);
        modelBuilder.Entity<ContactMessage>().HasIndex(x => x.CreatedAt);
    }

    public static async Task SeedAsync(ApplicationDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.AdminUsers.AnyAsync())
        {
            var admin = new AdminUser
            {
                FullName = "Rota Home Admin",
                Email = "admin@rotahome.com"
            };
            admin.PasswordHash = new PasswordHasher<AdminUser>().HashPassword(admin, "Admin123!");
            db.AdminUsers.Add(admin);
        }

        if (!await db.SiteSettings.AnyAsync()) db.SiteSettings.Add(new SiteSetting());
        if (!await db.HomePageContents.AnyAsync()) db.HomePageContents.Add(new HomePageContent());
        if (!await db.AboutPageContents.AnyAsync()) db.AboutPageContents.Add(new AboutPageContent());
        if (!await db.ContactInfos.AnyAsync()) db.ContactInfos.Add(new ContactInfo());

        if (!await db.HomeSliders.AnyAsync())
        {
            db.HomeSliders.AddRange(
                new HomeSlider
                {
                    Eyebrow = "Izmir Mobilya Showroom",
                    Title = "Izmir'in En Buyuk Mobilya Magazasi",
                    Subtitle = "Genis urun yelpazemiz, sik tasarimlarimiz ve kaliteli mobilya seceneklerimizle yasam alanlariniza deger katiyoruz.",
                    ButtonText = "Galeriyi Incele",
                    ButtonUrl = "/urunlerimiz",
                    ImagePath = "/theme/assets/images/slider/hero-Img-1.png",
                    SortOrder = 1
                },
                new HomeSlider
                {
                    Eyebrow = "Yasam Alanlari Icin Secki",
                    Title = "Mobilyada guven, kalite ve genis secenek",
                    Subtitle = "Salon, yemek odasi, yatak odasi ve tamamlayici dekorasyon urunlerini tek cati altinda kesfedin.",
                    ButtonText = "Bize Ulasin",
                    ButtonUrl = "/iletisim",
                    ImagePath = "/theme/assets/images/slider/hero-Img-2.png",
                    SortOrder = 2
                }
            );
        }

        var defaultCategories = new[]
        {
            new Category { Name = "Salon", SortOrder = 1 },
            new Category { Name = "Yemek Odasi", SortOrder = 2 },
            new Category { Name = "Yatak Odasi", SortOrder = 3 },
            new Category { Name = "Koltuk", SortOrder = 4 },
            new Category { Name = "Dekorasyon", SortOrder = 5 }
        };

        foreach (var category in defaultCategories)
        {
            if (!await db.Categories.AnyAsync(x => x.Name == category.Name))
            {
                db.Categories.Add(category);
            }
        }

        await db.SaveChangesAsync();

        if (!await db.GalleryItems.AnyAsync())
        {
            var categories = await db.Categories.ToDictionaryAsync(x => x.Name);
            db.GalleryItems.AddRange(
                new GalleryItem { Title = "Modern Salon Takimi", CategoryId = categories["Salon"].Id, ImagePath = "/theme/assets/images/shop/shop-1.jpg", SortOrder = 1 },
                new GalleryItem { Title = "Yemek Odasi Koleksiyonu", CategoryId = categories["Yemek Odasi"].Id, ImagePath = "/theme/assets/images/shop/shop-2.jpg", SortOrder = 2 },
                new GalleryItem { Title = "Yatak Odasi Tasarimi", CategoryId = categories["Yatak Odasi"].Id, ImagePath = "/theme/assets/images/shop/shop-3.jpg", SortOrder = 3 },
                new GalleryItem { Title = "Konforlu Koltuk Grubu", CategoryId = categories["Koltuk"].Id, ImagePath = "/theme/assets/images/shop/shop-4.jpg", SortOrder = 4 },
                new GalleryItem { Title = "Tamamlayici Dekorasyon", CategoryId = categories["Dekorasyon"].Id, ImagePath = "/theme/assets/images/portfolio/masonary-1.jpg", SortOrder = 5 },
                new GalleryItem { Title = "Premium Yasam Alani", CategoryId = categories["Salon"].Id, ImagePath = "/theme/assets/images/portfolio/masonary-2.jpg", SortOrder = 6 }
            );
        }

        await db.SaveChangesAsync();
    }
}
