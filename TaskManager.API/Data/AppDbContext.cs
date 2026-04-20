using Microsoft.EntityFrameworkCore;
using TaskManager.API.Models;

namespace TaskManager.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Ini akan menjadi nama tabel di database nanti
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductCategory> ProductCategories { get; set; }

    // Fungsi untuk mengisi data awal (Seeding)
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProductCategory>().HasData(
            new ProductCategory { Id = 1, Name = "Drink" },
            new ProductCategory { Id = 2, Name = "Food" }
        );

        // 2. Seed Data Product (Tambahkan ProductCategoryId)
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Kopi Hitam", Price = 15000, Stock = 50, ProductCategoryId = 1, ImageUrl = "" },
            new Product { Id = 2, Name = "Gula Aren", Price = 5000, Stock = 100, ProductCategoryId = 2, ImageUrl = "" },
            new Product { Id = 3, Name = "Susu UHT", Price = 20000, Stock = 30, ProductCategoryId = 1, ImageUrl = "" }
        );
    }
}