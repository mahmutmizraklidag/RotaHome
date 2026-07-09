using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RotaHome.Data;

#nullable disable

namespace RotaHome.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260706002000_AddSiteLogoPath")]
    public partial class AddSiteLogoPath : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LogoPath",
                table: "SiteSettings",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LogoPath",
                table: "SiteSettings");
        }
    }
}
