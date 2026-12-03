using FOODHUB.Models;
using Microsoft.EntityFrameworkCore;

namespace FOODHUB.Data;

public class FoodHubDbContext(DbContextOptions<FoodHubDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Fast Food", Description = "Quick and casual meals." },
            new Category { Id = 2, Name = "Italian", Description = "Italian food and pizza." },
            new Category { Id = 3, Name = "Desserts", Description = "Cakes, pastries, and sweets." });

        modelBuilder.Entity<Restaurant>().HasData(
            new Restaurant { Id = 1, Name = "Burger Corner", Address = "12 Main Street", CategoryId = 1 },
            new Restaurant { Id = 2, Name = "Pasta House", Address = "24 Market Road", CategoryId = 2 });
    }
}
