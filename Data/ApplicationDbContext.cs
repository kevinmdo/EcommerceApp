using EcommerceApp.Models;
using Humanizer;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Board Games" },
                new Category { CategoryId = 2, CategoryName = "Card Games" },
                new Category { CategoryId = 3, CategoryName = "Puzzles" }
            );

            builder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    CategoryId = 1,
                    ProductName = "Monopoly",
                    ProductDate = DateTime.Now,
                    Price = 20,
                    Description = "It’s a Family Game Night staple! Players buy, sell, dream, and scheme their way to riches with the Monopoly board game!",
                    ImageName = "monopoly.webp"
                },
                new Product
                {
                    ProductId = 2,
                    CategoryId = 2,
                    ProductName = "Uno",
                    ProductDate = DateTime.Now,
                    Price = 5.99m,
                    Description = "UNO is the classic and beloved card game that’s easy to pick up and impossible to put down!",
                    ImageName = "uno.webp"
                },
                new Product
                {
                    ProductId = 3,
                    CategoryId = 3,
                    ProductName = "Rainbow Mandala Mirage - 1000 Piece Jigsaw Puzzle",
                    ProductDate = DateTime.Now,
                    Price = 15.25m,
                    Description = "In this 1000-piece challenge, vibrant hues dance across each piece, creating a mesmerizing mandala that captivates and delights.",
                    ImageName = "mirage.webp"
                }
            );
        }
    }
}
