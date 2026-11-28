using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Listing> Listings => Set<Listing>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Listing>().Property(listing => listing.Price).HasPrecision(18, 2);
        modelBuilder.Entity<Listing>()
            .HasOne(listing => listing.Category)
            .WithMany(category => category.Listings)
            .HasForeignKey(listing => listing.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = -1, Name = "Satılık Daire" },
            new Category { Id = -2, Name = "Kiralık Daire" });

        modelBuilder.Entity<Listing>().HasData(
            new { Id = -1, Title = "Metroya yakın 2+1 daire", Description = "Aydınlık salonlu, ara kat daire.", City = "Ankara", Price = 3250000m, CategoryId = -1 },
            new { Id = -2, Title = "Merkezde eşyalı 1+1 daire", Description = "Toplu taşımaya ve alışverişe yürüme mesafesinde.", City = "İzmir", Price = 18500m, CategoryId = -2 });
    }
}
