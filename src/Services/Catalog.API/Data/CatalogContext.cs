using Catalog.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Data;

public sealed class CatalogContext(DbContextOptions<CatalogContext> options) : DbContext(options)
{
    public DbSet<CatalogItem> CatalogItems => Set<CatalogItem>();
    public DbSet<CatalogBrand> CatalogBrands => Set<CatalogBrand>();
    public DbSet<CatalogType> CatalogTypes => Set<CatalogType>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CatalogItem>().Property(x => x.Price).HasPrecision(18, 2);
        modelBuilder.Entity<CatalogItem>().HasIndex(x => x.Name);

        modelBuilder.Entity<CatalogBrand>().HasData(
            new CatalogBrand { Id = 1, Name = "Editorial independiente" },
            new CatalogBrand { Id = 2, Name = "Editorial universitaria" });

        modelBuilder.Entity<CatalogType>().HasData(
            new CatalogType { Id = 1, Name = "Novela" },
            new CatalogType { Id = 2, Name = "Tecnología" });
    }
}
