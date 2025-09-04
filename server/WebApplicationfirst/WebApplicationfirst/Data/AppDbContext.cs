using WebApplicationfirst.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplicationfirst.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> option) : base(option) { }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Price = 99.99M, Category = "Electronics" },
                new Product { Id = 2, Name = "Mobile", Price = 88.99M, Category = "Electronics" },
                new Product { Id = 3, Name = "Tablet", Price = 77.99M, Category = "Electronics" }
            );
        }
    }
}
