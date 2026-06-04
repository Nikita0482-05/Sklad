using Microsoft.EntityFrameworkCore;
using WarehouseShop.Shared.Models;
using WarehouseShop.Server.Services;

namespace WarehouseShop.Server.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }

        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=warehouse.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            string hashedPassword = PasswordHasher.HashPassword("admin123");

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = hashedPassword,
                    Role = "admin"
                }
            );

            // Тестовые товары
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Телевизор", Type = "Хрупкий", Quantity = 50, Location = "Стеллаж А1" },
                new Product { Id = 2, Name = "Ноутбук", Type = "Электроника", Quantity = 120, Location = "Стеллаж Б2" },
                new Product { Id = 3, Name = "Книги", Type = "Бумага", Quantity = 500, Location = "Стеллаж В3" }
            );
        }
    }
}