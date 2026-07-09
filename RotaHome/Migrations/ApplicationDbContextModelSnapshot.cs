using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RotaHome.Data;

#nullable disable

namespace RotaHome.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    partial class ApplicationDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "9.0.6")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("RotaHome.Models.AboutPageContent", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<string>("Body").IsRequired().HasMaxLength(1200).HasColumnType("nvarchar(1200)");
                b.Property<string>("ImagePath").IsRequired().HasMaxLength(250).HasColumnType("nvarchar(250)");
                b.Property<string>("Mission").IsRequired().HasMaxLength(500).HasColumnType("nvarchar(500)");
                b.Property<string>("Title").IsRequired().HasMaxLength(160).HasColumnType("nvarchar(160)");
                b.Property<string>("Vision").IsRequired().HasMaxLength(500).HasColumnType("nvarchar(500)");
                b.HasKey("Id");
                b.ToTable("AboutPageContents");
            });

            modelBuilder.Entity("RotaHome.Models.AdminUser", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
                b.Property<string>("Email").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
                b.Property<string>("FullName").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
                b.Property<bool>("IsActive").HasColumnType("bit");
                b.Property<string>("PasswordHash").IsRequired().HasColumnType("nvarchar(max)");
                b.HasKey("Id");
                b.HasIndex("Email").IsUnique();
                b.ToTable("AdminUsers");
            });

            modelBuilder.Entity("RotaHome.Models.ContactInfo", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<string>("Address").IsRequired().HasMaxLength(250).HasColumnType("nvarchar(250)");
                b.Property<string>("Email").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
                b.Property<string>("MapEmbedUrl").IsRequired().HasMaxLength(1000).HasColumnType("nvarchar(1000)");
                b.Property<string>("Phone").IsRequired().HasMaxLength(30).HasColumnType("nvarchar(30)");
                b.Property<string>("WorkingHours").IsRequired().HasMaxLength(160).HasColumnType("nvarchar(160)");
                b.HasKey("Id");
                b.ToTable("ContactInfos");
            });

            modelBuilder.Entity("RotaHome.Models.ContactMessage", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
                b.Property<string>("Email").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
                b.Property<string>("FullName").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
                b.Property<bool>("IsRead").HasColumnType("bit");
                b.Property<string>("Message").IsRequired().HasMaxLength(1500).HasColumnType("nvarchar(1500)");
                b.Property<string>("Phone").IsRequired().HasMaxLength(30).HasColumnType("nvarchar(30)");
                b.HasKey("Id");
                b.HasIndex("CreatedAt");
                b.ToTable("ContactMessages");
            });

            modelBuilder.Entity("RotaHome.Models.Category", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<bool>("IsActive").HasColumnType("bit");
                b.Property<string>("Name").IsRequired().HasMaxLength(80).HasColumnType("nvarchar(80)");
                b.Property<int>("SortOrder").HasColumnType("int");
                b.HasKey("Id");
                b.HasIndex("Name").IsUnique();
                b.HasIndex("SortOrder");
                b.ToTable("Categories");
            });

            modelBuilder.Entity("RotaHome.Models.GalleryItem", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<int>("CategoryId").HasColumnType("int");
                b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
                b.Property<string>("Description").HasMaxLength(500).HasColumnType("nvarchar(500)");
                b.Property<string>("ImagePath").IsRequired().HasMaxLength(250).HasColumnType("nvarchar(250)");
                b.Property<bool>("IsActive").HasColumnType("bit");
                b.Property<int>("SortOrder").HasColumnType("int");
                b.Property<string>("Title").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
                b.HasKey("Id");
                b.HasIndex("CategoryId");
                b.HasIndex("SortOrder");
                b.ToTable("GalleryItems");
            });

            modelBuilder.Entity("RotaHome.Models.HomePageContent", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<string>("CtaText").IsRequired().HasMaxLength(300).HasColumnType("nvarchar(300)");
                b.Property<string>("CtaTitle").IsRequired().HasMaxLength(180).HasColumnType("nvarchar(180)");
                b.Property<string>("FeatureText").IsRequired().HasMaxLength(700).HasColumnType("nvarchar(700)");
                b.Property<string>("FeatureTitle").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
                b.Property<string>("HeroImagePath").IsRequired().HasMaxLength(250).HasColumnType("nvarchar(250)");
                b.Property<string>("HeroSubtitle").IsRequired().HasMaxLength(300).HasColumnType("nvarchar(300)");
                b.Property<string>("HeroTitle").IsRequired().HasMaxLength(160).HasColumnType("nvarchar(160)");
                b.HasKey("Id");
                b.ToTable("HomePageContents");
            });

            modelBuilder.Entity("RotaHome.Models.HomeSlider", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<string>("ButtonText").IsRequired().HasMaxLength(80).HasColumnType("nvarchar(80)");
                b.Property<string>("ButtonUrl").IsRequired().HasMaxLength(250).HasColumnType("nvarchar(250)");
                b.Property<string>("Eyebrow").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
                b.Property<string>("ImagePath").IsRequired().HasMaxLength(250).HasColumnType("nvarchar(250)");
                b.Property<bool>("IsActive").HasColumnType("bit");
                b.Property<int>("SortOrder").HasColumnType("int");
                b.Property<string>("Subtitle").IsRequired().HasMaxLength(400).HasColumnType("nvarchar(400)");
                b.Property<string>("Title").IsRequired().HasMaxLength(180).HasColumnType("nvarchar(180)");
                b.HasKey("Id");
                b.HasIndex("SortOrder");
                b.ToTable("HomeSliders");
            });

            modelBuilder.Entity("RotaHome.Models.SiteSetting", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<string>("FacebookUrl").HasMaxLength(250).HasColumnType("nvarchar(250)");
                b.Property<string>("InstagramUrl").HasMaxLength(250).HasColumnType("nvarchar(250)");
                b.Property<string>("LogoPath").HasMaxLength(250).HasColumnType("nvarchar(250)");
                b.Property<string>("LogoText").HasMaxLength(250).HasColumnType("nvarchar(250)");
                b.Property<string>("MainMessage").IsRequired().HasMaxLength(160).HasColumnType("nvarchar(160)");
                b.Property<string>("MetaDescription").IsRequired().HasMaxLength(180).HasColumnType("nvarchar(180)");
                b.Property<string>("SiteTitle").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
                b.HasKey("Id");
                b.ToTable("SiteSettings");
            });

            modelBuilder.Entity("RotaHome.Models.GalleryItem", b =>
            {
                b.HasOne("RotaHome.Models.Category", "Category")
                    .WithMany("GalleryItems")
                    .HasForeignKey("CategoryId")
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

                b.Navigation("Category");
            });

            modelBuilder.Entity("RotaHome.Models.Category", b =>
            {
                b.Navigation("GalleryItems");
            });
        }
    }
}
