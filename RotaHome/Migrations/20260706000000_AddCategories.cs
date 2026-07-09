using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RotaHome.Data;

#nullable disable

namespace RotaHome.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260706000000_AddCategories")]
    public partial class AddCategories : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.Sql(
                """
                INSERT INTO Categories (Name, SortOrder, IsActive)
                SELECT Category, ROW_NUMBER() OVER (ORDER BY Category), CAST(1 AS bit)
                FROM (
                    SELECT DISTINCT NULLIF(LTRIM(RTRIM(Category)), '') AS Category
                    FROM GalleryItems
                ) AS Source
                WHERE Category IS NOT NULL
                """);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM Categories)
                BEGIN
                    INSERT INTO Categories (Name, SortOrder, IsActive)
                    VALUES (N'Genel', 1, CAST(1 AS bit))
                END
                """);

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "GalleryItems",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE GalleryItems
                SET CategoryId = Categories.Id
                FROM GalleryItems
                INNER JOIN Categories ON Categories.Name = NULLIF(LTRIM(RTRIM(GalleryItems.Category)), '')
                """);

            migrationBuilder.Sql(
                """
                UPDATE GalleryItems
                SET CategoryId = (SELECT TOP 1 Id FROM Categories ORDER BY SortOrder, Id)
                WHERE CategoryId IS NULL
                """);

            migrationBuilder.DropColumn(
                name: "Category",
                table: "GalleryItems");

            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "GalleryItems",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GalleryItems_CategoryId",
                table: "GalleryItems",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_SortOrder",
                table: "Categories",
                column: "SortOrder");

            migrationBuilder.AddForeignKey(
                name: "FK_GalleryItems_Categories_CategoryId",
                table: "GalleryItems",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GalleryItems_Categories_CategoryId",
                table: "GalleryItems");

            migrationBuilder.DropIndex(
                name: "IX_GalleryItems_CategoryId",
                table: "GalleryItems");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "GalleryItems",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(
                """
                UPDATE GalleryItems
                SET Category = Categories.Name
                FROM GalleryItems
                INNER JOIN Categories ON Categories.Id = GalleryItems.CategoryId
                """);

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "GalleryItems");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
