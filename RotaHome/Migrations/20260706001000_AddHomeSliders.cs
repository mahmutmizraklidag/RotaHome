using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RotaHome.Data;

#nullable disable

namespace RotaHome.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260706001000_AddHomeSliders")]
    public partial class AddHomeSliders : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HomeSliders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Eyebrow = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Subtitle = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    ButtonText = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ButtonUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomeSliders", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HomeSliders_SortOrder",
                table: "HomeSliders",
                column: "SortOrder");

            migrationBuilder.Sql(
                """
                INSERT INTO HomeSliders (Eyebrow, Title, Subtitle, ButtonText, ButtonUrl, ImagePath, SortOrder, IsActive)
                SELECT TOP 1
                    N'Izmir Mobilya Showroom',
                    HeroTitle,
                    HeroSubtitle,
                    N'Galeriyi Incele',
                    N'/urunlerimiz',
                    HeroImagePath,
                    1,
                    CAST(1 AS bit)
                FROM HomePageContents
                WHERE NOT EXISTS (SELECT 1 FROM HomeSliders)
                """);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM HomeSliders)
                BEGIN
                    INSERT INTO HomeSliders (Eyebrow, Title, Subtitle, ButtonText, ButtonUrl, ImagePath, SortOrder, IsActive)
                    VALUES (N'Izmir Mobilya Showroom', N'Izmir''in En Buyuk Mobilya Magazasi', N'Genis urun yelpazemiz, sik tasarimlarimiz ve kaliteli mobilya seceneklerimizle yasam alanlariniza deger katiyoruz.', N'Galeriyi Incele', N'/urunlerimiz', N'/theme/assets/images/slider/hero-Img-1.png', 1, CAST(1 AS bit))
                END
                """);

            migrationBuilder.Sql(
                """
                INSERT INTO HomeSliders (Eyebrow, Title, Subtitle, ButtonText, ButtonUrl, ImagePath, SortOrder, IsActive)
                SELECT N'Yasam Alanlari Icin Secki', N'Mobilyada guven, kalite ve genis secenek', N'Salon, yemek odasi, yatak odasi ve tamamlayici dekorasyon urunlerini tek cati altinda kesfedin.', N'Bize Ulasin', N'/iletisim', N'/theme/assets/images/slider/hero-Img-2.png', 2, CAST(1 AS bit)
                WHERE NOT EXISTS (SELECT 1 FROM HomeSliders WHERE SortOrder = 2)
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HomeSliders");
        }
    }
}
