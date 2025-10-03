using Microsoft.EntityFrameworkCore;
using PantryTracker.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace PantryTracker.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Location> Locations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Pantry" },
                new Category { Id = 2, Name = "Refrigerator" },
                new Category { Id = 3, Name = "Freezer" }
            );

            // Seed Locations
            modelBuilder.Entity<Location>().HasData(
                new Location { Id = 1, Name = "Pantry" },
                new Location { Id = 2, Name = "Fridge" },
                new Location { Id = 3, Name = "Freezer" }
            );

            // Seed InventoryItems
            modelBuilder.Entity<InventoryItem>().HasData(
                new InventoryItem { Id = 1, Name = "Milk", Quantity = 1, LocationId = 2, CategoryId = 2 },
                new InventoryItem { Id = 2, Name = "Rice", Quantity = 5, LocationId = 1, CategoryId = 1 },
                new InventoryItem { Id = 3, Name = "Eggs", Quantity = 12, LocationId = 2, CategoryId = 2 }
            );
        }
    }
}
