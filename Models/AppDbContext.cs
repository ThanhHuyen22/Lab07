using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Lab07.Models
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình decimal cho Price
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            // Seed Category
            modelBuilder.Entity<Category>().HasData(

                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Son môi"
                },

                new Category
                {
                    CategoryId = 2,
                    CategoryName = "Kem dưỡng"
                },

                new Category
                {
                    CategoryId = 3,
                    CategoryName = "Sữa rửa mặt"
                },

                new Category
                {
                    CategoryId = 4,
                    CategoryName = "Nước hoa"
                }

            );

            // Seed Product
            modelBuilder.Entity<Product>().HasData(

                new Product
                {
                    ProductId = 1,
                    ProductName = "Son Dior",
                    Price = 500000,
                    CategoryId = 1,
                    ImageUrl = "son-dior.jpg"
                },

new Product
{
    ProductId = 2,
    ProductName = "Kem dưỡng Laneige",
    Price = 750000,
    CategoryId = 2,
    ImageUrl = "kem-duong-laneige.jpg"
},

new Product
{
    ProductId = 3,
    ProductName = "Sữa rửa mặt Cerave",
    Price = 350000,
    CategoryId = 3,
    ImageUrl = "cerave.jpg"
},

new Product
{
    ProductId = 4,
    ProductName = "Nước hoa Chanel",
    Price = 1500000,
    CategoryId = 4,
    ImageUrl = "nuoc-hoa-chanel.jpg"
}

            );
        }
    }
}